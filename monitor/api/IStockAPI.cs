namespace Monitor.api;
using Monitor.data;

public interface IStockAPI{
    public Task<double> GetStockValue(string stockName, CancellationToken ct = default);
    public Task<StockInfo?> GetStockInfo(string stockName, CancellationToken ct = default);
}