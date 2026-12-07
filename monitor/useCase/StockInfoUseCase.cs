namespace Monitor.useCase;
using Monitor.repository;
using Monitor.api;
using Monitor.data;


class StockInfoUseCase
{
    private readonly IStockPriceRepository _stockPriceRepo;
    public StockInfoUseCase(string apiKey)
    {
        _stockPriceRepo = new StockPriceRepositoryImpl(new StockApiImpl(apiKey)); 
    }


    public async Task<StockInfo?> GetStockInfo(string stockName)
    {
        return await _stockPriceRepo.GetStockInfo(stockName);
    }
}