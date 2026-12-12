using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Bulky.Tests;

public class WebEndpointsIntegrationTests : IClassFixture<BulkyWebFactory>
{
    private readonly HttpClient _client;

    public WebEndpointsIntegrationTests(BulkyWebFactory factory)
    {
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task Home_Index_RendersCatalogAndFilterControls()
    {
        var response = await _client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("Pirrate of Carrabian", html);
        Assert.Contains("Search Books", html);
    }

    [Fact]
    public async Task Home_Index_SearchWithNoMatchShowsEmptyMessage()
    {
        var response = await _client.GetAsync("/?search=NonExistentBookTitleXYZ");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("No books matched your filter criteria", html);
    }

    [Theory]
    [InlineData("/Admin/Order")]
    [InlineData("/Admin/UserManagement")]
    [InlineData("/Customer/Cart")]
    public async Task ProtectedRoutes_RedirectUnauthenticatedUsersToLogin(string path)
    {
        var response = await _client.GetAsync(path);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Identity/Account/Login", response.Headers.Location?.ToString());
    }
}
