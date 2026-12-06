namespace Monitor;
using System;

public interface IStockPriceRepository{
    IObservable<double> observeStock(string stock);
}