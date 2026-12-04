using Car.Application.Abstractions;
using Car.Domain.Activity;
using Car.Domain.Common;
using Car.Domain.Security;
using Car.Evidence.Application;
using Car.Evidence.Domain;
using Car.Evidence.Infrastructure;
using Car.Infrastructure.Activity;
using Microsoft.EntityFrameworkCore;

namespace Car.Evidence.Tests.Infrastructure;

public sealed class UploadAttachmentTests : IClassFixture<SqliteFixture>, IDisposable
{
    private static readonly byte[] Pdf = [0x25, 0x50, 0x44, 0x46, 0x2D, 0x31];
    private static readonly DateTimeOffset Now = new(2026, 12, 4, 8, 0, 0, TimeSpan.Zero);

    private readonly SqliteFixture _database;
    private readonly string _folder = Path.Combine(Path.GetTempPath(), $"car-evidence-{Guid.NewGuid():N}");
    private readonly LocalFileStore _store;

    public UploadAttachmentTests(SqliteFixture database)
    {
        _database = database;
        _store = new LocalFileStore(_folder);
    }

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    [Fact]
    public async Task Upload_stores_the_file_under_a_GUID_name_lists_it_and_records_history()
    {
        var carId = await SeedCarAsync(CarStatus.Open);

        var uploaded = await UploadAsync(carId, "My Evidence.pdf", Pdf);

        Assert.True(uploaded.IsSuccess, uploaded.Error?.Message);
        Assert.Equal("My Evidence.pdf", uploaded.Value.FileName);
        Assert.Equal("application/pdf", uploaded.Value.ContentType);
        Assert.Equal(Pdf.Length, uploaded.Value.SizeBytes);
        Assert.Equal("asha", uploaded.Value.UploadedBy);

        var onDisk = Directory.GetFiles(_folder).Single();
        Assert.True(Guid.TryParseExact(Path.GetFileName(onDisk), "N", out _), "stored under a GUID name");
        Assert.DoesNotContain("Evidence", Path.GetFileName(onDisk), StringComparison.Ordinal);
        Assert.Equal(Pdf, await File.ReadAllBytesAsync(onDisk));

        await using var read = _database.CreateContext();
        var list = await new ListAttachmentsHandler(read).HandleAsync(new ListAttachmentsQuery(carId), CancellationToken.None);
        Assert.Equal("My Evidence.pdf", list.Value.Single().FileName);

        var history = await read.Set<CarHistoryEntry>().Where(h => h.CarId == carId).SingleAsync();
        Assert.Equal("AttachmentAdded", history.Action);
        Assert.Equal("My Evidence.pdf", history.NewValue);
        Assert.Equal("asha", history.UserId);
    }

    [Fact]
    public async Task List_returns_only_the_files_of_that_car_oldest_first()
    {
        var carId = await SeedCarAsync(CarStatus.Open);
        var otherCar = await SeedCarAsync(CarStatus.Open);
        await UploadAsync(carId, "a.pdf", Pdf);
        await UploadAsync(carId, "b.pdf", Pdf);
        await UploadAsync(otherCar, "other.pdf", Pdf);

        await using var read = _database.CreateContext();
        var list = await new ListAttachmentsHandler(read).HandleAsync(new ListAttachmentsQuery(carId), CancellationToken.None);

        Assert.Equal(["a.pdf", "b.pdf"], list.Value.Select(i => i.FileName));
    }

    [Theory]
    [InlineData("malware.exe")]
    [InlineData("../x.pdf")]
    public async Task A_refused_file_leaves_no_file_row_or_history_behind(string name)
    {
        var carId = await SeedCarAsync(CarStatus.Open);

        var result = await UploadAsync(carId, name, Pdf);

        Assert.True(result.IsFailure);
        await AssertNothingWrittenAsync(carId);
    }

    [Fact]
    public async Task An_oversize_file_is_refused()
    {
        var carId = await SeedCarAsync(CarStatus.Open);
        var big = new byte[AttachmentRules.MaxBytes + 1];
        Pdf.CopyTo(big, 0);

        var result = await UploadAsync(carId, "big.pdf", big);

        Assert.Equal("evidence.too_large", result.Error!.Code);
        await AssertNothingWrittenAsync(carId);
    }

    [Theory]
    [InlineData(CarStatus.Closed)]
    [InlineData(CarStatus.Cancelled)]
    public async Task A_closed_or_cancelled_car_refuses_new_files(CarStatus status)
    {
        var carId = await SeedCarAsync(status);

        var result = await UploadAsync(carId, "late.pdf", Pdf);

        Assert.Equal(ErrorType.Conflict, result.Error!.Type);
        Assert.Equal("evidence.car_locked", result.Error.Code);
        await AssertNothingWrittenAsync(carId);
    }

    [Fact]
    public async Task An_unknown_car_is_not_found()
    {
        var result = await UploadAsync(Guid.NewGuid(), "a.pdf", Pdf);

        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
    }

    [Fact]
    public async Task Download_returns_the_same_bytes_with_the_original_name_and_the_allow_list_type()
    {
        var carId = await SeedCarAsync(CarStatus.Open);
        var uploaded = await UploadAsync(carId, "My Evidence.pdf", Pdf);

        var result = await DownloadAsync(uploaded.Value.Id);

        Assert.True(result.IsSuccess, result.Error?.Message);
        await using var content = result.Value.Content;
        using var copy = new MemoryStream();
        await content.CopyToAsync(copy);
        Assert.Equal(Pdf, copy.ToArray());
        Assert.Equal("My Evidence.pdf", result.Value.FileName);
        Assert.Equal("application/pdf", result.Value.ContentType);
    }

    [Fact]
    public async Task Download_still_works_after_the_car_is_closed()
    {
        var carId = await SeedCarAsync(CarStatus.Open);
        var uploaded = await UploadAsync(carId, "kept.pdf", Pdf);
        await using (var write = _database.CreateContext())
        {
            var car = await write.Set<CarRequest>().SingleAsync(c => c.Id == carId);
            car.Status = CarStatus.Closed;
            await write.SaveChangesAsync();
        }

        var result = await DownloadAsync(uploaded.Value.Id);

        Assert.True(result.IsSuccess);
        await result.Value.Content.DisposeAsync();
    }

    [Fact]
    public async Task Download_of_an_unknown_file_is_not_found()
    {
        var result = await DownloadAsync(Guid.NewGuid());

        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
    }

    [Fact]
    public async Task Download_is_not_found_when_the_file_is_gone_from_storage()
    {
        var carId = await SeedCarAsync(CarStatus.Open);
        var uploaded = await UploadAsync(carId, "gone.pdf", Pdf);
        File.Delete(Directory.GetFiles(_folder).Single());

        var result = await DownloadAsync(uploaded.Value.Id);

        Assert.Equal("evidence.file_missing", result.Error!.Code);
    }

    [Fact]
    public async Task Remove_deletes_the_row_and_the_stored_file_and_records_history()
    {
        var carId = await SeedCarAsync(CarStatus.Open);
        var uploaded = await UploadAsync(carId, "old.pdf", Pdf);

        var result = await RemoveAsync(uploaded.Value.Id, new FakeUser("asha"));

        Assert.True(result.IsSuccess, result.Error?.Message);
        Assert.Empty(Directory.GetFiles(_folder));
        await using var read = _database.CreateContext();
        Assert.False(await read.Set<Attachment>().AnyAsync(a => a.CarId == carId));
        var history = await read.Set<CarHistoryEntry>().Where(h => h.CarId == carId).OrderBy(h => h.At).ToListAsync();
        Assert.Contains(history, h => h.Action == "AttachmentRemoved" && h.OldValue == "old.pdf" && h.UserId == "asha");
        Assert.Contains(history, h => h.Action == "AttachmentAdded");
    }

    [Theory]
    [InlineData(CarStatus.Closed)]
    [InlineData(CarStatus.Cancelled)]
    public async Task A_closed_or_cancelled_car_refuses_removal_and_keeps_everything(CarStatus status)
    {
        var carId = await SeedCarAsync(CarStatus.Open);
        var uploaded = await UploadAsync(carId, "keep.pdf", Pdf);
        await SetStatusAsync(carId, status);

        var result = await RemoveAsync(uploaded.Value.Id, new FakeUser("asha"));

        Assert.Equal("evidence.car_locked", result.Error!.Code);
        Assert.Single(Directory.GetFiles(_folder));
        await using var read = _database.CreateContext();
        Assert.True(await read.Set<Attachment>().AnyAsync(a => a.CarId == carId));
        Assert.False(await read.Set<CarHistoryEntry>().AnyAsync(h => h.CarId == carId && h.Action == "AttachmentRemoved"));
    }

    [Fact]
    public async Task Someone_else_cannot_remove_a_file_but_an_owner_or_approver_can()
    {
        var carId = await SeedCarAsync(CarStatus.Open);
        var first = await UploadAsync(carId, "a.pdf", Pdf);
        var second = await UploadAsync(carId, "b.pdf", Pdf);
        var third = await UploadAsync(carId, "c.pdf", Pdf);

        var stranger = await RemoveAsync(first.Value.Id, new FakeUser("ben"));
        var owner = await RemoveAsync(second.Value.Id, new RoleUser("ben", Roles.Owner));
        var approver = await RemoveAsync(third.Value.Id, new RoleUser("cy", Roles.Approver));

        Assert.Equal(ErrorType.Forbidden, stranger.Error!.Type);
        Assert.True(owner.IsSuccess);
        Assert.True(approver.IsSuccess);
        Assert.Single(Directory.GetFiles(_folder));
    }

    [Fact]
    public async Task Removing_an_unknown_file_is_not_found()
    {
        var result = await RemoveAsync(Guid.NewGuid(), new FakeUser("asha"));

        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
    }

    [Fact]
    public async Task Removal_still_succeeds_when_the_stored_file_is_already_gone()
    {
        var carId = await SeedCarAsync(CarStatus.Open);
        var uploaded = await UploadAsync(carId, "gone.pdf", Pdf);
        File.Delete(Directory.GetFiles(_folder).Single());

        var result = await RemoveAsync(uploaded.Value.Id, new FakeUser("asha"));

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task The_file_store_refuses_any_key_that_is_not_a_GUID_name()
    {
        using var content = new MemoryStream(Pdf);

        await Assert.ThrowsAsync<ArgumentException>(() => _store.SaveAsync("../x", content, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => _store.OpenReadAsync("../../secret", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => _store.DeleteAsync("..", CancellationToken.None));
        Assert.Empty(Directory.GetFiles(_folder));
    }

    private async Task<Result<AttachmentItem>> UploadAsync(Guid carId, string name, byte[] content)
    {
        await using var write = _database.CreateContext();
        var user = new FakeUser("asha");
        var clock = new FixedClock(Now);
        var handler = new UploadAttachmentHandler(write, _store, user, new ActivityRecorder(write, user, clock), clock);
        using var stream = new MemoryStream(content);
        return await handler.HandleAsync(new UploadAttachmentCommand(carId, name, stream), CancellationToken.None);
    }

    private async Task<Result<AttachmentItem>> RemoveAsync(Guid attachmentId, ICurrentUser user)
    {
        await using var write = _database.CreateContext();
        var recorder = new ActivityRecorder(write, user, new FixedClock(Now));
        return await new RemoveAttachmentHandler(write, _store, user, recorder)
            .HandleAsync(new RemoveAttachmentCommand(attachmentId), CancellationToken.None);
    }

    private async Task SetStatusAsync(Guid carId, CarStatus status)
    {
        await using var write = _database.CreateContext();
        var car = await write.Set<CarRequest>().SingleAsync(c => c.Id == carId);
        car.Status = status;
        await write.SaveChangesAsync();
    }

    private sealed class RoleUser(string id, string role) : ICurrentUser
    {
        public string? Id => id;

        public bool IsAuthenticated => true;

        public bool IsInRole(string requested) => requested == role;
    }

    private async Task<Result<AttachmentFile>> DownloadAsync(Guid attachmentId)
    {
        await using var read = _database.CreateContext();
        return await new GetAttachmentFileHandler(read, _store)
            .HandleAsync(new GetAttachmentFileQuery(attachmentId), CancellationToken.None);
    }

    private async Task<Guid> SeedCarAsync(CarStatus status)
    {
        await using var write = _database.CreateContext();
        var car = new CarRequest
        {
            Id = Guid.NewGuid(),
            Number = $"CAR-{Guid.NewGuid():N}"[..16],
            Title = "Test",
            Description = "Test",
            Severity = "Low",
            InitiatorId = "asha",
            CreatedAt = Now,
            Status = status,
        };
        write.Set<CarRequest>().Add(car);
        await write.SaveChangesAsync();
        return car.Id;
    }

    private async Task AssertNothingWrittenAsync(Guid carId)
    {
        Assert.Empty(Directory.GetFiles(_folder));
        await using var read = _database.CreateContext();
        Assert.False(await read.Set<Attachment>().AnyAsync(a => a.CarId == carId));
        Assert.False(await read.Set<CarHistoryEntry>().AnyAsync(h => h.CarId == carId));
    }
}
