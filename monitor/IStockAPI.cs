namespace Monitor;


public interface IStockAPI{
    public Task<double> getStockValue(string stockName, CancellationToken ct = default);
}