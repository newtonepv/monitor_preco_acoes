namespace Monitor.useCase;
using System.Reactive.Linq;
using Monitor.repository;
using Monitor.api;


class StockPriceMonitoringUseCase
{
    private readonly IStockPriceRepository _stockPriceRepo;
    private IDisposable? _subscription;
    private bool _printedMonitoringConfirmation;
    public StockPriceMonitoringUseCase(string apiKey)
    {
        _stockPriceRepo = new StockPriceRepositoryImpl(new StockApiImpl(apiKey)); 
        _printedMonitoringConfirmation = false;
    }


    public void MonitorStockPrice(string stockName, double upperBound, double lowerBound, int timeoutMinutes,Action<double, bool> outOfBoundsCallback, Action<string> errorCallback)
    {
        _subscription = _stockPriceRepo.ObserveStock(stockName).Subscribe(
            price =>
            {
                if(_printedMonitoringConfirmation == false){
                    Console.WriteLine($"Está monitorando a ação {stockName}");
                    _printedMonitoringConfirmation = true;
                }
                if( price > upperBound || price < lowerBound)
                {
                    outOfBoundsCallback(price, price < lowerBound);
                    Task.Delay(TimeSpan.FromMinutes(timeoutMinutes)).Wait();
                }
            },
            error => errorCallback(error.ToString())
        );
    }
    public void StopMonitoringStockPrice()
    {
        _subscription?.Dispose();
        _subscription = null; //no nosso caso não precisa mas se pra frente quisermos continuar o programa, isso permite remonitorar uma ação
    }
}