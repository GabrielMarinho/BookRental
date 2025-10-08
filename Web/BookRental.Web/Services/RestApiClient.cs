using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace BookRental.Web.Services;

public class RestApiClient(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor) : IRestApiClient
{
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private HttpClient CreateClient()
    {
        var client = _httpClientFactory.CreateClient("RestApi");
        var token = _httpContextAccessor.HttpContext?.User?.Claims.FirstOrDefault(c => c.Type == "token")?.Value;
        if (!string.IsNullOrWhiteSpace(token))
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        return client;
    }

    public async Task<LoginResult?> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        var client = CreateClient();
        var payload = JsonSerializer.Serialize(new { email, password }, JsonOptions);
        var response = await client.PostAsync("login", new StringContent(payload, Encoding.UTF8, "application/json"), ct);
        if (!response.IsSuccessStatusCode)
            return null;
        var stream = await response.Content.ReadAsStreamAsync(ct);
        return await JsonSerializer.DeserializeAsync<LoginResult>(stream, JsonOptions, ct);
    }

    public async Task<BookListResult?> GetBooksAsync(int pageNumber = 1, int pageSize = 50, string? term = null, CancellationToken ct = default)
    {
        var client = CreateClient();
        var url = $"books?pageNumber={pageNumber}&pageSize={pageSize}" + (string.IsNullOrWhiteSpace(term) ? string.Empty : $"&term={Uri.EscapeDataString(term)}");
        var response = await client.GetAsync(url, ct);
        if (!response.IsSuccessStatusCode)
            return null;
        var stream = await response.Content.ReadAsStreamAsync(ct);
        return await JsonSerializer.DeserializeAsync<BookListResult>(stream, JsonOptions, ct);
    }

    public async Task<BookDetailResult?> GetBookDetailAsync(Guid identifier, CancellationToken ct = default)
    {
        var client = CreateClient();
        var response = await client.GetAsync($"book/{identifier}", ct);
        if (!response.IsSuccessStatusCode)
            return null;
        var stream = await response.Content.ReadAsStreamAsync(ct);
        return await JsonSerializer.DeserializeAsync<BookDetailResult>(stream, JsonOptions, ct);
    }

    public async Task<bool> RentBookAsync(Guid identifier, CancellationToken ct = default)
    {
        var client = CreateClient();
        var response = await client.PutAsync($"book/{identifier}/rent", new StringContent("", Encoding.UTF8, "application/json"), ct);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ReturnBookAsync(Guid identifier, CancellationToken ct = default)
    {
        var client = CreateClient();
        var response = await client.PostAsync($"book/{identifier}/return", new StringContent("", Encoding.UTF8, "application/json"), ct);
        return response.IsSuccessStatusCode;
    }
}
