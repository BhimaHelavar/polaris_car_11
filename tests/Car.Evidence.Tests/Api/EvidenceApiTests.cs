using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Car.Domain.Common;
using Car.Evidence.Application;
using Car.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Car.Evidence.Tests.Api;

/// <summary>Signs in whoever is named in the X-Test-User header. Used only by these tests.</summary>
internal sealed class TestAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "Test";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("X-Test-User", out var user))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var identity = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, user.ToString())], SchemeName);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName)));
    }
}

public sealed class EvidenceApiTests : IClassFixture<EvidenceWebFactory>, IDisposable
{
    private static readonly byte[] Pdf = [0x25, 0x50, 0x44, 0x46, 0x2D, 0x31];

    private readonly string _storeFolder = Path.Combine(Path.GetTempPath(), $"car-evidence-web-{Guid.NewGuid():N}");
    private readonly WebApplicationFactory<Program> _app;
    private readonly HttpClient _client;

    public EvidenceApiTests(EvidenceWebFactory factory)
    {
        _app = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("Evidence:StorePath", _storeFolder);
            builder.ConfigureTestServices(services =>
                services.AddAuthentication(TestAuthHandler.SchemeName)
                    .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { }));
        });
        _client = _app.CreateClient();
        _client.DefaultRequestHeaders.Add("X-Test-User", "asha");
    }

    public void Dispose()
    {
        _client.Dispose();
        _app.Dispose();
        if (Directory.Exists(_storeFolder))
        {
            Directory.Delete(_storeFolder, recursive: true);
        }
    }

    [Fact]
    public async Task Upload_then_list_shows_the_file()
    {
        var carId = await SeedCarAsync(CarStatus.Open);

        var upload = await UploadAsync(carId, "evidence.pdf", Pdf);

        Assert.Equal(HttpStatusCode.Created, upload.StatusCode);
        var created = await upload.Content.ReadFromJsonAsync<AttachmentItem>();
        Assert.Equal("evidence.pdf", created!.FileName);
        Assert.Equal("asha", created.UploadedBy);

        var list = await _client.GetFromJsonAsync<List<AttachmentItem>>($"/api/v1/cars/{carId}/attachments");
        Assert.Equal(created.Id, list!.Single().Id);
    }

    [Fact]
    public async Task Files_are_stored_under_a_GUID_name_in_the_private_folder_and_the_response_hides_it()
    {
        var carId = await SeedCarAsync(CarStatus.Open);

        var upload = await UploadAsync(carId, "secret plan.pdf", Pdf);
        var body = await upload.Content.ReadAsStringAsync();

        var stored = Directory.GetFiles(_storeFolder).Single();
        Assert.True(Guid.TryParseExact(Path.GetFileName(stored), "N", out _));
        Assert.DoesNotContain(Path.GetFileName(stored), body, StringComparison.Ordinal);
        Assert.DoesNotContain("storedName", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Download_returns_the_file_as_an_attachment_with_its_original_name()
    {
        var carId = await SeedCarAsync(CarStatus.Open);
        var created = await (await UploadAsync(carId, "Audit report.pdf", Pdf)).Content.ReadFromJsonAsync<AttachmentItem>();

        var response = await _client.GetAsync($"/api/v1/attachments/{created!.Id}/file");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(Pdf, await response.Content.ReadAsByteArrayAsync());
        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("attachment", response.Content.Headers.ContentDisposition?.DispositionType);
        Assert.Equal("Audit report.pdf", response.Content.Headers.ContentDisposition?.FileNameStar
            ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"'));
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
    }

    [Fact]
    public async Task Download_of_an_unknown_file_returns_404_and_a_path_trick_in_the_id_never_reaches_the_store()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/v1/attachments/{Guid.NewGuid()}/file")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/api/v1/attachments/..%2F..%2Fcar.db/file")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/api/v1/attachments/not-a-guid/file")).StatusCode);
    }

    [Fact]
    public async Task Download_without_a_session_returns_401()
    {
        var carId = await SeedCarAsync(CarStatus.Open);
        var created = await (await UploadAsync(carId, "a.pdf", Pdf)).Content.ReadFromJsonAsync<AttachmentItem>();
        using var anonymous = _app.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync($"/api/v1/attachments/{created!.Id}/file")).StatusCode);
    }

    [Fact]
    public async Task Remove_returns_204_and_the_file_is_gone_from_the_list_the_download_and_the_disk()
    {
        var carId = await SeedCarAsync(CarStatus.Open);
        var created = await (await UploadAsync(carId, "old.pdf", Pdf)).Content.ReadFromJsonAsync<AttachmentItem>();

        var removed = await _client.DeleteAsync($"/api/v1/attachments/{created!.Id}");

        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Empty(await _client.GetFromJsonAsync<List<AttachmentItem>>($"/api/v1/cars/{carId}/attachments") ?? []);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/v1/attachments/{created.Id}/file")).StatusCode);
        Assert.Empty(Directory.GetFiles(_storeFolder));
    }

    [Fact]
    public async Task Remove_is_refused_with_409_once_the_car_is_closed()
    {
        var carId = await SeedCarAsync(CarStatus.Open);
        var created = await (await UploadAsync(carId, "keep.pdf", Pdf)).Content.ReadFromJsonAsync<AttachmentItem>();
        using (var scope = _app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CarDbContext>();
            var car = await db.Set<CarRequest>().FindAsync(carId);
            car!.Status = CarStatus.Closed;
            await db.SaveChangesAsync();
        }

        var response = await _client.DeleteAsync($"/api/v1/attachments/{created!.Id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Single(Directory.GetFiles(_storeFolder));
    }

    [Fact]
    public async Task Remove_by_someone_else_returns_403_and_an_unknown_file_returns_404()
    {
        var carId = await SeedCarAsync(CarStatus.Open);
        var created = await (await UploadAsync(carId, "mine.pdf", Pdf)).Content.ReadFromJsonAsync<AttachmentItem>();
        using var stranger = _app.CreateClient();
        stranger.DefaultRequestHeaders.Add("X-Test-User", "ben");

        Assert.Equal(HttpStatusCode.Forbidden, (await stranger.DeleteAsync($"/api/v1/attachments/{created!.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.DeleteAsync($"/api/v1/attachments/{Guid.NewGuid()}")).StatusCode);
        Assert.Single(Directory.GetFiles(_storeFolder));
    }

    [Fact]
    public async Task Remove_without_a_session_returns_401()
    {
        var carId = await SeedCarAsync(CarStatus.Open);
        var created = await (await UploadAsync(carId, "a.pdf", Pdf)).Content.ReadFromJsonAsync<AttachmentItem>();
        using var anonymous = _app.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.DeleteAsync($"/api/v1/attachments/{created!.Id}")).StatusCode);
        Assert.Single(Directory.GetFiles(_storeFolder));
    }

    [Fact]
    public async Task The_private_folder_is_not_inside_wwwroot_and_nothing_is_served_from_it()
    {
        var carId = await SeedCarAsync(CarStatus.Open);
        await UploadAsync(carId, "evidence.pdf", Pdf);
        var stored = Path.GetFileName(Directory.GetFiles(_storeFolder).Single());

        Assert.DoesNotContain("wwwroot", _storeFolder, StringComparison.OrdinalIgnoreCase);

        foreach (var path in new[] { $"/{stored}", $"/attachments/{stored}", $"/App_Data/attachments/{stored}" })
        {
            var response = await _client.GetAsync(path);
            Assert.NotEqual("application/pdf", response.Content.Headers.ContentType?.MediaType);
            Assert.DoesNotContain("%PDF", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData("malware.exe")]
    [InlineData("../x.pdf")]
    [InlineData("..%2Fx.pdf")]
    public async Task A_disallowed_type_or_a_path_trick_is_refused(string name)
    {
        var carId = await SeedCarAsync(CarStatus.Open);

        var response = await UploadAsync(carId, name, Pdf);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(Directory.GetFiles(_storeFolder));
    }

    [Fact]
    public async Task A_file_over_5_MB_is_refused()
    {
        var carId = await SeedCarAsync(CarStatus.Open);
        var big = new byte[(5 * 1024 * 1024) + 1];
        Pdf.CopyTo(big, 0);

        var response = await UploadAsync(carId, "big.pdf", big);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(Directory.GetFiles(_storeFolder));
    }

    [Fact]
    public async Task A_huge_upload_is_cut_off_by_the_request_size_limit()
    {
        var carId = await SeedCarAsync(CarStatus.Open);

        var response = await UploadAsync(carId, "huge.pdf", new byte[8 * 1024 * 1024]);

        Assert.False(response.IsSuccessStatusCode);
        Assert.Empty(Directory.GetFiles(_storeFolder));
    }

    [Theory]
    [InlineData(CarStatus.Closed)]
    [InlineData(CarStatus.Cancelled)]
    public async Task A_closed_or_cancelled_car_refuses_new_files(CarStatus status)
    {
        var carId = await SeedCarAsync(status);

        var response = await UploadAsync(carId, "late.pdf", Pdf);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Empty(Directory.GetFiles(_storeFolder));
    }

    [Fact]
    public async Task An_unknown_car_returns_404_for_upload_and_list()
    {
        var unknown = Guid.NewGuid();

        Assert.Equal(HttpStatusCode.NotFound, (await UploadAsync(unknown, "a.pdf", Pdf)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/v1/cars/{unknown}/attachments")).StatusCode);
    }

    [Fact]
    public async Task Without_a_session_upload_and_list_return_401()
    {
        using var anonymous = _app.CreateClient();
        var carId = await SeedCarAsync(CarStatus.Open);

        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync($"/api/v1/cars/{carId}/attachments")).StatusCode);

        using var form = FormWith("a.pdf", Pdf);
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.PostAsync($"/api/v1/cars/{carId}/attachments", form)).StatusCode);
    }

    private static MultipartFormDataContent FormWith(string fileName, byte[] content)
    {
        var file = new ByteArrayContent(content);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        return new MultipartFormDataContent { { file, "file", fileName } };
    }

    private async Task<HttpResponseMessage> UploadAsync(Guid carId, string fileName, byte[] content)
    {
        using var form = FormWith(fileName, content);
        return await _client.PostAsync($"/api/v1/cars/{carId}/attachments", form);
    }

    private async Task<Guid> SeedCarAsync(CarStatus status)
    {
        using var scope = _app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CarDbContext>();
        var car = new CarRequest
        {
            Id = Guid.NewGuid(),
            Number = $"CAR-{Guid.NewGuid():N}"[..16],
            Title = "Test",
            Description = "Test",
            Severity = "Low",
            InitiatorId = "asha",
            CreatedAt = DateTimeOffset.UtcNow,
            Status = status,
        };
        db.Set<CarRequest>().Add(car);
        await db.SaveChangesAsync();
        return car.Id;
    }
}
