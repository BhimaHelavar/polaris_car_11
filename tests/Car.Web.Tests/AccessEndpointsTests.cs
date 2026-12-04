using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Car.Web.Tests;

public sealed class AccessEndpointsTests(CarWebFactory factory) : IClassFixture<CarWebFactory>
{
    public const string Password = "Test-Only-Passw0rd!";

    private HttpClient NewClient() =>
        factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = true });

    private static Task<HttpResponseMessage> LoginAsync(HttpClient client, string userName, string password) =>
        client.PostAsJsonAsync("/auth/login", new { userName, password });

    [Fact]
    public async Task Login_sets_an_http_only_strict_cookie_and_me_returns_the_user()
    {
        var client = NewClient();

        var login = await LoginAsync(client, "asha.initiator", Password);

        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var cookie = Assert.Single(login.Headers.GetValues("Set-Cookie"), c => c.StartsWith("car.session=", StringComparison.Ordinal));
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);

        var me = await client.GetAsync("/api/v1/me");
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        Assert.Contains("Asha Rao", await me.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Wrong_password_is_401_and_sets_no_cookie()
    {
        var response = await LoginAsync(NewClient(), "asha.initiator", "wrong");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.False(response.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task Me_without_a_session_is_401()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await NewClient().GetAsync("/api/v1/me")).StatusCode);
    }

    [Fact]
    public async Task User_list_needs_the_owner_role()
    {
        var initiator = NewClient();
        await LoginAsync(initiator, "asha.initiator", Password);
        var noRole = NewClient();
        await LoginAsync(noRole, "noel.norole", Password);
        var owner = NewClient();
        await LoginAsync(owner, "omar.owner", Password);

        Assert.Equal(HttpStatusCode.Forbidden, (await initiator.GetAsync("/api/v1/users")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await noRole.GetAsync("/api/v1/users")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await owner.GetAsync("/api/v1/users")).StatusCode);
    }

    [Fact]
    public async Task Logout_ends_the_session()
    {
        var client = NewClient();
        await LoginAsync(client, "priya.approver", Password);

        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync("/auth/logout", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/me")).StatusCode);
    }

    [Fact]
    public async Task Five_wrong_passwords_lock_the_account()
    {
        var client = NewClient();
        for (var i = 0; i < 5; i++)
        {
            await LoginAsync(client, "noel.norole", "wrong");
        }

        Assert.Equal(HttpStatusCode.Unauthorized, (await LoginAsync(client, "noel.norole", Password)).StatusCode);
    }
}
