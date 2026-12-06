using Monitor;
using System.Text.Json;
using Monitor.Data;

if (args.Length<3){

    Console.WriteLine($"O programa vai fechar porque faltam {3-args.Length} argumentos, você precisa informar:\n- O ticker da ação na B3\n- O limite superior para ativar o alarme\n- O limite inferior para ativar o alarme");
    Environment.Exit(1);

} //este caso é um erro porque não existem argumentos suficientes para rodar a funcionalidade básica 
if(args.Length>0){
    string stockName = args[0];
    double upperBound = Double.Parse(args[1]);
    double lowerBound = Double.Parse(args[2]);

    JsonSerializerOptions options = new JsonSerializerOptions();
    options.PropertyNameCaseInsensitive = true;

    string json = await File.ReadAllTextAsync("config.json");

    var config = JsonSerializer.Deserialize<Config>(json);

    

    StockPriceMonitoringUseCase monitoringUseCase = new StockPriceMonitoringUseCase();
    monitoringUseCase.monitorStockPrice("PETR4", upperBound, lowerBound, price => Console.WriteLine(price), error => Console.WriteLine(error));
    Console.ReadKey(intercept: true);
    monitoringUseCase.stopMonitoringStockPrice();


}
