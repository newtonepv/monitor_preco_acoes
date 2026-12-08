namespace Monitor.api;
using Monitor.data;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Net.Http.Json;
using Fastenshtein;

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
            string? similar = await GetSimilarTicker(stockName, ct);
            if (similar != null)
            {
                Console.WriteLine($"Voce quis dizer: {similar}?");
            }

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
            string? similar = await GetSimilarTicker(stockName, ct);
            if (similar != null)
            {
                Console.WriteLine($"Voce quis dizer: {similar}?");
            }
            return null;
        }
    }

    private async Task<string?> GetSimilarTicker(string wrongTicker, CancellationToken ct = default)
    {
        List<string> allPossibleTickers = await  GetAllTickers(ct);
        if(allPossibleTickers.Count == 0)
        {
            return null;
        }
        wrongTicker = wrongTicker.ToUpperInvariant();
        string prefix = wrongTicker;
        if (wrongTicker.Length > 4)
        {
            prefix = wrongTicker[..4];
        }

        return allPossibleTickers
                        .Select(t => (Ticker: t, DistanceFromWrong: Fastenshtein.Levenshtein.Distance(wrongTicker, t)))
                        .Where(tuple => tuple.DistanceFromWrong<=2)
                        .OrderBy(tuple => tuple.DistanceFromWrong)
                        .ThenByDescending(tuple => tuple.Ticker.StartsWith(prefix))
                        .Select(tuple => tuple.Ticker)
                        .FirstOrDefault(); //default é nulo

    }

    private async Task<List<string>> GetAllTickers(CancellationToken ct = default)
    {
        int page=1;
        bool continueToNextPage=true;
        List<string> tickers = new List<string>();
        try{
            do
            {
                JsonElement response = await _http.GetFromJsonAsync<JsonElement>($"v2/tickers?limit=2000&page={page}&sortBy=symbol&sortOrder=asc&type=stock", ct);
                page++;
                continueToNextPage = response.GetProperty("pagination").GetProperty("hasNextPage").GetBoolean();

                foreach(JsonElement tickerJson in response.GetProperty("results").EnumerateArray())
                {
                    string? ticker = tickerJson.GetProperty("symbol").GetString();
                    if(ticker != null){
                        tickers.Add(ticker);
                    }
                }
            } while(continueToNextPage);

        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            Console.WriteLine("erro na consulta à api na função GetAllTickers");
        }
        return tickers;
    } 
} 
