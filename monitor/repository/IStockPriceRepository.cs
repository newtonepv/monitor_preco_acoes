namespace Monitor;
using System;

public interface IStockPriceRepository{
    IObservable<double> ObserveStock(string stock);
}