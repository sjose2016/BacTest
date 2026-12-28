using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ProductCatalog.Api.Tests;

public sealed class ProductApiTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Health_returns_healthy_status()
    {
        using var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var body = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        Assert.Equal("healthy", body.RootElement.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Swagger_document_lists_product_routes()
    {
        using var response = await _client.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var body = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var paths = body.RootElement.GetProperty("paths");
        Assert.True(paths.TryGetProperty("/api/products", out _));
        Assert.True(paths.TryGetProperty("/api/products/{id}", out _));
    }

    [Fact]
    public async Task Products_can_be_created_listed_read_updated_and_deleted()
    {
        using var createResponse = await _client.PostAsJsonAsync(
            "/api/products",
            new { name = "Widget", price = 9.99m });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<ProductResponse>()
            ?? throw new Xunit.Sdk.XunitException("Create response did not contain a product.");
        Assert.Equal("Widget", created.Name);
        Assert.Equal(9.99m, created.Price);
        Assert.Equal($"/api/products/{created.Id}", createResponse.Headers.Location?.OriginalString);

        var listed = await _client.GetFromJsonAsync<ProductResponse[]>("/api/products");
        Assert.Contains(listed ?? [], product => product.Id == created.Id);

        var fetched = await _client.GetFromJsonAsync<ProductResponse>($"/api/products/{created.Id}");
        Assert.Equal(created, fetched);

        using var updateResponse = await _client.PutAsJsonAsync(
            $"/api/products/{created.Id}",
            new { name = "Widget Plus", price = 12.50m });
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updated = await updateResponse.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.Equal("Widget Plus", updated?.Name);
        Assert.Equal(12.50m, updated?.Price);

        using var deleteResponse = await _client.DeleteAsync($"/api/products/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        using var afterDelete = await _client.GetAsync($"/api/products/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
    }

    [Fact]
    public async Task Get_missing_product_returns_not_found()
    {
        using var response = await _client.GetAsync($"/api/products/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_missing_product_returns_not_found()
    {
        using var response = await _client.PutAsJsonAsync(
            $"/api/products/{Guid.NewGuid()}",
            new { name = "Widget", price = 9.99m });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_missing_product_returns_not_found()
    {
        using var response = await _client.DeleteAsync($"/api/products/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_with_invalid_fields_returns_validation_errors()
    {
        using var response = await _client.PostAsJsonAsync(
            "/api/products",
            new { name = " ", price = -1m });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var body = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var errors = body.RootElement.GetProperty("errors");
        Assert.True(errors.TryGetProperty("name", out _));
        Assert.True(errors.TryGetProperty("price", out _));
    }

    [Fact]
    public async Task Update_with_invalid_fields_returns_bad_request()
    {
        using var createResponse = await _client.PostAsJsonAsync(
            "/api/products",
            new { name = "Widget", price = 9.99m });
        var created = await createResponse.Content.ReadFromJsonAsync<ProductResponse>()
            ?? throw new Xunit.Sdk.XunitException("Create response did not contain a product.");

        using var response = await _client.PutAsJsonAsync(
            $"/api/products/{created.Id}",
            new { name = "", price = -1m });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private sealed record ProductResponse(Guid Id, string Name, decimal Price);
}
