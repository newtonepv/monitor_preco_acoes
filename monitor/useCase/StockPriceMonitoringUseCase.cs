namespace Monitor.useCase;
using System.Reactive.Linq;
using Monitor.repository;
using Monitor.api;


class StockPriceMonitoringUseCase
{
    private readonly IStockPriceRepository _stockPriceRepo;
    private IDisposable? _subscription;
    public StockPriceMonitoringUseCase(string apiKey)
    {
        _stockPriceRepo = new StockPriceRepositoryImpl(new StockApiImpl(apiKey)); 
    }


    public void MonitorStockPrice(string stockName, double upperBound, double lowerBound, int timeoutMinutes,Action<double> outOfBoundsCallback, Action<string> errorCallback)
    {
        _subscription = _stockPriceRepo.ObserveStock(stockName).Subscribe(
            price =>
            {
                if( price > upperBound || price < lowerBound)
                {
                    outOfBoundsCallback(price);
                    Console.WriteLine($"Enviou email, aguardando {timeoutMinutes} para monitorar denovo");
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