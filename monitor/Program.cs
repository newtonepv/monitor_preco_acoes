
using System.Text.Json;
using Monitor.data;
using Monitor.useCase;

if (args.Length<3){

    Console.WriteLine($"O programa vai fechar porque faltam {3-args.Length} argumentos, você precisa informar:\n- O ticker da ação na B3\n- O limite superior para ativar o alarme\n- O limite inferior para ativar o alarme");
    Environment.Exit(1);

} //este caso é um erro porque não existem argumentos suficientes para rodar a funcionalidade básica 

async Task<Config> ReadConfigs()
{
    JsonSerializerOptions options = new JsonSerializerOptions();
    options.PropertyNameCaseInsensitive = true;

    string json = await File.ReadAllTextAsync("config.json");
    Config? config = JsonSerializer.Deserialize<Config>(json, options);
    if(config == null)
    {
        Environment.Exit(1);
        //tratar exeção
    }
    return config!;
}

if(args.Length>0){
    string stockName = args[0];
    double upperBound = Double.Parse(args[1]);
    double lowerBound = Double.Parse(args[2]);
    
    Config config = await ReadConfigs();

    EmailSendUseCase emailSendUseCase = await EmailSendUseCase.AsyncConstructor(config.HostEmail, config.HostAppPassword, config.Recipient);
    StockPriceMonitoringUseCase monitoringUseCase = new StockPriceMonitoringUseCase(config.StockPricesAPIKey);

    monitoringUseCase.MonitorStockPrice(stockName, upperBound, lowerBound, price => emailSendUseCase.SendEmail($"O preço da ação {stockName}",$"O preço está em: {price}"), error => Console.WriteLine(error));

    Console.ReadKey(intercept: true);
    monitoringUseCase.StopMonitoringStockPrice();
    emailSendUseCase.DisconnectEmail();
}
