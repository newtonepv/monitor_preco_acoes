namespace Monitor;


public interface IStockAPI{
    public Task<double> GetStockValue(string stockName, CancellationToken ct = default);
}