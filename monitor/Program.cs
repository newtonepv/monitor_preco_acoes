
using System.Text.Json;
using Monitor.data;
using Monitor.useCase;

string EmailHtmlBodyMaker(double price, string stockName, double lowerBound, double upperBound, string brokerURL, bool buyOrder)
{
    if(buyOrder){
        return $@"
            <h3>Alerta: {stockName} passou do limite inferior</h3>
            <p>Preço atual: <b>{price}</b></p>
            <ul>          
                <li>Limite inferior: {lowerBound}</li>
                <li>Diferença: {(lowerBound-price).ToString()}</li>
            </ul>
            <p><a href=""{brokerURL}"">Acesse o seu broker</a></p>";
    }
    else
    {
        return $@"
            <h3>Alerta: {stockName} passou do limite superior</h3>
            <p>Preço atual: <b>{price}</b></p>
            <ul>          
                <li>Limite superior: {upperBound}</li>
                <li>Diferença: {(price-upperBound).ToString()}</li>
            </ul>
            <p><a href=""{brokerURL}"">Acesse o seu broker</a></p>";
    }
}
string EmailTextBodyMaker(double price, string stockName, double lowerBound, double upperBound, string brokerURL, bool buyOrder)
{
    if(buyOrder){
        return $"Alerta: {stockName} passou do limite inferior.\n" +
                $"Preço atual: {price}\n" +
                $"Limite inferior: {lowerBound}\n" +
                $"Diferença: {(lowerBound-price).ToString()}\n" +
                $"Acesse seu broker: {brokerURL}";
    }
    else
    {
        return $"Alerta: {stockName} passou do limite superior.\n" +
                $"Preço atual: {price}\n" +
                $"Limite superior: {upperBound}\n" +
                $"Diferença: {(price-upperBound).ToString()}\n" +
                $"Acesse seu broker: {brokerURL}";
    }
}
string EmailSubjectMaker(double price, string stockName, double lowerBound, double upperBound, string brokerURL, bool buyOrder)
{
    if(buyOrder){
        return $"Alerta: Compre a ação {stockName}!\n";
    }
    else
    {
        return $"Alerta: Venda a ação {stockName}!\n";
    }
}

void PrintStockInfo(StockQuote quote)
{
    Console.WriteLine($"Símbolo: {quote.Symbol}");
    Console.WriteLine($"Nome: {quote.LongName ?? quote.ShortName}");
    Console.WriteLine($"Moeda: {quote.Currency}");
    Console.WriteLine($"Preço atual: {quote.RegularMarketPrice}");
    Console.WriteLine($"Variação: {quote.RegularMarketChange}");
    Console.WriteLine($"Variação %: {quote.RegularMarketChangePercent}");
    Console.WriteLine($"Abertura: {quote.RegularMarketOpen}");
    Console.WriteLine($"Fechamento anterior: {quote.RegularMarketPreviousClose}");
    Console.WriteLine($"Máxima do dia: {quote.RegularMarketDayHigh}");
    Console.WriteLine($"Mínima do dia: {quote.RegularMarketDayLow}");
    Console.WriteLine($"Máxima 52 semanas: {quote.FiftyTwoWeekHigh}");
    Console.WriteLine($"Mínima 52 semanas: {quote.FiftyTwoWeekLow}");
    Console.WriteLine($"Volume: {quote.RegularMarketVolume}");
    Console.WriteLine($"Valor de mercado: {quote.MarketCap}");
    Console.WriteLine($"Limite superior sugerido: {quote.RegularMarketDayHigh ?? quote.FiftyTwoWeekHigh}");
    Console.WriteLine($"Limite inferior sugerido: {quote.RegularMarketDayLow ?? quote.FiftyTwoWeekLow}");
}
async Task<EmailSendUseCase> CreateEmailSendUseCase(string hostEmail, string hostAppPassword, string recipient, string smtpHost, int smtpPort)
{
    EmailSendUseCase? emailSendUseCase = null;
    try{
        emailSendUseCase = await EmailSendUseCase.AsyncConstructor(hostEmail, hostAppPassword, recipient, smtpHost, smtpPort);
    } catch (MailKit.Net.Smtp.SmtpProtocolException)
    {
        Console.WriteLine("Corrija os dados sobre o host e a senha do app");
        Environment.Exit(1);
    } catch(Exception e) when(e is System.UriFormatException or System.Net.Sockets.SocketException)
    {
        Console.WriteLine("Insira um servidor smtp válido");
        Environment.Exit(1);
    }
    catch (TimeoutException e)
    {
        Console.WriteLine(e.Message);
        Environment.Exit(1);
    }
    
    return emailSendUseCase!;
}

async Task<Config> ReadConfigs()
{
    JsonSerializerOptions options = new JsonSerializerOptions();
    options.PropertyNameCaseInsensitive = true;

    string json = await File.ReadAllTextAsync("config.json");
    Config? config = null;
    try
    {
        config = JsonSerializer.Deserialize<Config>(json, options);
    }
    catch (JsonException e) when (e.Message.Contains("The JSON value could not be converted to System.Int32"))
    {
        Console.WriteLine("Digite um numero inteiro no campo 'TimeoutMinutes' e no campo 'SmtpPort' do config.json");
        Environment.Exit(1);
    }
    catch (JsonException e) when (e.Message.Contains("The JSON value could not be converted to System.String."))
    {
        Console.WriteLine("Envolva com \" os camposHostEmail, \"HostAppPassword\", \"Recipient\", \"StockPricesAPIKey\", \"BrokerURL\" e \"SmtpHost\" e no campo 'SmtpPort' do config.json");
        Environment.Exit(1);
    }
    if(config == null)
    {
        Console.WriteLine("Preencha corretamente as configurações");
        Environment.Exit(1);
    }
    return config!;
}
if (args.Length != 3 && args.Length != 1)
{
    Console.WriteLine($"faltam {3-args.Length} argumentos, você precisa informar:\n- O ticker da ação na B3\n- O limite superior para ativar o alarme\n- O limite inferior para ativar o alarme");
}
if (args.Length==1){
    
    Config config = await ReadConfigs();

    StockInfoUseCase stockInfoUseCase = new StockInfoUseCase(config.StockPricesAPIKey);

    StockInfo? stockInfo = await stockInfoUseCase.GetStockInfo(args[0]);

    if(stockInfo!= null){ 
        PrintStockInfo(stockInfo.Results.Last());
    }
}
if(args.Length==3){
    string stockName = args[0];
    double upperBound;
    double lowerBound;
    try{
        upperBound = Double.Parse(args[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture);
        lowerBound = Double.Parse(args[2], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture);
    }catch (Exception){
        Console.WriteLine("Escreva corretamente 2 decimais, com ponto e sem vírgula\nUm exemplo correto de entrada é: 'PETR4 42.88 40.10'");
        return;
    }
    
    Config config = await ReadConfigs();

    EmailSendUseCase emailSendUseCase= await CreateEmailSendUseCase(config.HostEmail, config.HostAppPassword, config.Recipient, config.SmtpHost, config.SmtpPort);
        
    StockPriceMonitoringUseCase monitoringUseCase = new StockPriceMonitoringUseCase(config.StockPricesAPIKey);


    monitoringUseCase.MonitorStockPrice(stockName, upperBound, lowerBound, config.TimeoutMinutes,
                                                                    async (price,isPriceBelow) => {
                                                                                    await emailSendUseCase.SendEmail(
                                                                                                                    EmailSubjectMaker(price, stockName, lowerBound, upperBound, config.BrokerURL, isPriceBelow), 
                                                                                                                    EmailTextBodyMaker(price, stockName, lowerBound, upperBound, config.BrokerURL, isPriceBelow), 
                                                                                                                    EmailHtmlBodyMaker(price, stockName, lowerBound, upperBound, config.BrokerURL, isPriceBelow));
                                                                                    Console.WriteLine($"Enviou email, aguardando {config.TimeoutMinutes} minutos para monitorar denovo");
                                                                                    },
                                                                    async error => 
                                                                    {
                                                                        monitoringUseCase.StopMonitoringStockPrice();
                                                                        await emailSendUseCase.DisconnectEmail();
                                                                        Environment.Exit(1);
                                                                    });
    

    Console.ReadKey(intercept: true);
    monitoringUseCase.StopMonitoringStockPrice();
    await emailSendUseCase.DisconnectEmail();
}
