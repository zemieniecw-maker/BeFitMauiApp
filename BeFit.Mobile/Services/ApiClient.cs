using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace BeFit.Mobile.Services;

public class ApiClient
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions JsonOpt = new(JsonSerializerDefaults.Web);

    public ApiClient(HttpClient http) => _http = http;

    public void SetBearer(string? token)
    {
        _http.DefaultRequestHeaders.Authorization = token is null
            ? null
            : new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<T?> GetAsync<T>(string path)
    {
        var res = await _http.GetAsync(path);
        if (!res.IsSuccessStatusCode) return default;
        var json = await res.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(json, JsonOpt);
    }

    public async Task<(bool ok, string? error, TOut? data)> PostAsync<TIn, TOut>(string path, TIn body)
    {
        var json = JsonSerializer.Serialize(body, JsonOpt);
        var res = await _http.PostAsync(path, new StringContent(json, Encoding.UTF8, "application/json"));
        var content = await res.Content.ReadAsStringAsync();
        if (!res.IsSuccessStatusCode) return (false, content, default);
        return (true, null, JsonSerializer.Deserialize<TOut>(content, JsonOpt));
    }

    public async Task<(bool ok, string? error)> PostAsync<TIn>(string path, TIn body)
    {
        var json = JsonSerializer.Serialize(body, JsonOpt);
        var res = await _http.PostAsync(path, new StringContent(json, Encoding.UTF8, "application/json"));
        var content = await res.Content.ReadAsStringAsync();
        return res.IsSuccessStatusCode ? (true, null) : (false, content);
    }

    public async Task<(bool ok, string? error)> PutAsync<TIn>(string path, TIn body)
    {
        var json = JsonSerializer.Serialize(body, JsonOpt);
        var res = await _http.PutAsync(path, new StringContent(json, Encoding.UTF8, "application/json"));
        var content = await res.Content.ReadAsStringAsync();
        return res.IsSuccessStatusCode ? (true, null) : (false, content);
    }

    public async Task<(bool ok, string? error)> DeleteAsync(string path)
    {
        var res = await _http.DeleteAsync(path);
        var content = await res.Content.ReadAsStringAsync();
        return res.IsSuccessStatusCode ? (true, null) : (false, content);
    }
}

