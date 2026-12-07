namespace Monitor.data;

public class Config{
    public string HostEmail {get; set; } = "";
    public string HostAppPassword {get; set; } = "";
    public string Recipient {get; set; } = "";
    public string StockPricesAPIKey {get; set; } = "";
    public string BrokerURL {get; set; } = "";
    public int TimeoutMinutes {get; set; }
    public string SmtpHost {get; set; } = "smtp.gmail.com";
    public int SmtpPort {get; set; } = 587;
}