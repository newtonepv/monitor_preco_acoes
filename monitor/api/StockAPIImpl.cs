namespace Monitor.api;
using Monitor.data;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Net.Http.Json;

public class StockApiImpl: IStockAPI
{
    private HttpClient _http;
    private string _apiKey;

    public StockApiImpl(string apiKey)
    {
        _apiKey = apiKey;
        _http = new HttpClient { BaseAddress = new Uri("https://brapi.dev/api/") };
    }

    public async Task<double> GetStockValue(string stockName, CancellationToken ct = default)
    {
        StockAPIResponse? response = await _http.GetFromJsonAsync<StockAPIResponse>($"quote/{stockName}", ct);
        if (response != null && response.Results.Count > 0)
        {
          return response.Results.Last().RegularMarketPrice;
        }
        else
        {
            throw new InvalidOperationException($"Erro na api");
        }
    }
} 
