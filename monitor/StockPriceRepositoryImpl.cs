namespace Monitor;
using System;
using System.Reactive.Linq;
public class StockPriceRepositoryImpl: IStockPriceRepository
{
    private readonly IStockAPI _stockAPI;
    public StockPriceRepositoryImpl(IStockAPI stockAPI)
    {
        _stockAPI = stockAPI;
    }
    public IObservable<double> observeStock(string stock)
    {
        return Observable
                        .Timer(TimeSpan.Zero, TimeSpan.FromSeconds(5))//começa no 0
                        .Select(_ => Observable.FromAsync(ct => _stockAPI.getStockValue(stock,ct)))
                        .Concat()//só roda denovo depois que a API retornar (evitando multiplas threads)
                        .DistinctUntilChanged();
    }
}