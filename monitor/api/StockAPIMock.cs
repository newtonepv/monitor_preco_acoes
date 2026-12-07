namespace Monitor.api;
using Monitor.data;
using System;

public static class RandomExtensions
{
    public static double NextGaussian(this Random rng, double media = 0, double desvioPadrao = 1)
    {
        double u1 = 1.0 - rng.NextDouble(); //evita 0
        double u2 = rng.NextDouble();

        double z = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);

        return media + desvioPadrao * z;
    }
}

public class StockAPIMock : IStockAPI{
    private Random _random;
    public StockAPIMock(string apiKey)
    {
        _random = new Random(64);
    }
    public async Task<double> GetStockValue(string stockName, CancellationToken ct = default){
        await Task.Delay(200, ct); // simulando demora da rede
        return _random.NextGaussian(30, 1);
    }
    public async Task<StockInfo?> GetStockInfo(string stockName, CancellationToken ct = default){
        return new StockInfo();
    }
}