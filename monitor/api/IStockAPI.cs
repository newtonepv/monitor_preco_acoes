namespace Monitor.api;


public interface IStockAPI{
    public Task<double> GetStockValue(string stockName, CancellationToken ct = default);
}