namespace Monitor.api;
using Monitor.data;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Net.Http.Json;
using System.Diagnostics.CodeAnalysis;

public class StockApiImpl: IStockAPI
{
    private HttpClient _http;
    private string _apiKey;

    public StockApiImpl(string apiKey)
    {
        _apiKey = apiKey;
        _http = new HttpClient { BaseAddress = new Uri("https://brapi.dev/api/") };
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
    }

    public async Task<double> GetStockValue(string stockName, CancellationToken ct = default)
    {
        StockInfo? response;
        try
        {
            response = await _http.GetFromJsonAsync<StockInfo>($"quote/{stockName}", ct);
            return response!.Results.Last().RegularMarketPrice;
        }
        catch (HttpRequestException e) when (e.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            Console.WriteLine($"O ticker {stockName} não existe na B3.");
            throw new InvalidOperationException($"O ticker {stockName} não existe na B3.", e);
        }
    }
    public async Task<StockInfo?> GetStockInfo(string stockName, CancellationToken ct = default)
    {
        StockInfo? response;
        try
        {
        response = await _http.GetFromJsonAsync<StockInfo>($"quote/{stockName}", ct);
        return response;
        }
        catch (HttpRequestException e) when (e.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            Console.WriteLine($"O ticker {stockName} não existe na B3.");
            return null;
        }
    }
} 
