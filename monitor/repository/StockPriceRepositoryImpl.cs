namespace Monitor.repository;
using System;
using Monitor.api;
using System.Reactive.Linq;
public class StockPriceRepositoryImpl: IStockPriceRepository
{
    private readonly IStockAPI _stockAPI;
    public StockPriceRepositoryImpl(IStockAPI stockAPI)
    {
        _stockAPI = stockAPI;
    }
    public IObservable<double> ObserveStock(string stock)
    {
        return Observable
                        .Timer(TimeSpan.Zero, TimeSpan.FromSeconds(5))//começa no 0
                        .Select(_ => Observable.FromAsync(ct => _stockAPI.GetStockValue(stock,ct)))
                        .Concat()//só roda denovo depois que a API retornar (evitando multiplas threads)
                        .DistinctUntilChanged();
    }
}