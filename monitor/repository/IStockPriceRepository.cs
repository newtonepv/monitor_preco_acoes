namespace Monitor.repository;
using System;

public interface IStockPriceRepository{
    IObservable<double> ObserveStock(string stock);
}