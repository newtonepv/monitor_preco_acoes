namespace Monitor.repository;
using Monitor.data;
using System;

public interface IStockPriceRepository{
    IObservable<double> ObserveStock(string stock);
    Task<StockInfo?> GetStockInfo(string stock);
}