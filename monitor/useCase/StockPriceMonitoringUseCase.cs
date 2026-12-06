namespace Monitor.useCase;
using System.Reactive.Linq;
using Monitor.repository;
using Monitor.api;


class StockPriceMonitoringUseCase
{
    private readonly IStockPriceRepository _stockPriceRepo;
    private bool _isOutOfBounds;
    private IDisposable? _subscription;
    public StockPriceMonitoringUseCase(string apiKey)
    {
        _stockPriceRepo = new StockPriceRepositoryImpl(new StockApiImpl(apiKey)); //usando API mockada
        _isOutOfBounds = false;
    }


    public void MonitorStockPrice(string stockName, double upperBound, double lowerBound, Action<double> outOfBoundsCallback, Action<string> errorCallback)
    {
        _subscription = _stockPriceRepo.ObserveStock(stockName).Subscribe(
            price =>
            {
                if( (price > upperBound || price < lowerBound) && !_isOutOfBounds )
                {
                    _isOutOfBounds = true;
                    outOfBoundsCallback(price);
                    Console.WriteLine("Enviou email");
                }
                else if (_isOutOfBounds)
                {
                    _isOutOfBounds = false;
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