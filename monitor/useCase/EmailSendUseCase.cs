namespace Monitor.useCase;

using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.ComponentModel;

public class EmailSendUseCase
{
    private readonly string _host;
    private readonly string _appPassWord;
    private readonly string _recipient;
    private readonly SmtpClient _smtp = new SmtpClient();

    private EmailSendUseCase(string host, string appPassWord, string recipient)
    {
        _host = host;
        _appPassWord = appPassWord;
        _recipient = recipient;
    }

    public static async Task<EmailSendUseCase> AsyncConstructor(string host, string appPassWord, string recipient, string smtpHost, int smtpPort){//factory para poder fazer um construtor assíncrono
        EmailSendUseCase instance = new EmailSendUseCase(host, appPassWord, recipient);
        

        await instance.ConnectAsync(smtpHost, smtpPort);
        return instance;
    }

    private async Task ConnectAsync(string smtpHost, int smtpPort)
    {   

        CancellationToken ct = new CancellationTokenSource(TimeSpan.FromSeconds(30)).Token;
        try{
            await _smtp.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.Auto, ct);
            await _smtp.AuthenticateAsync(_host, _appPassWord, ct);
        }catch (OperationCanceledException)
        {
            throw new TimeoutException("A conexão com o email não respondeu em 15seg, provávelmente a porta selecionada não é compativel com o host smtp informado");
        }
        
    }

    public async Task SendEmail(string emailSubject, string emailBodyTxt, string emailBodyHtml){

        MimeMessage message = new MimeMessage();
        message.From.Add(new MailboxAddress("Monitor de ações", _host));
        message.To.Add(new MailboxAddress("Destinatário", _recipient));
        message.Subject = emailSubject;
        
        BodyBuilder body = new BodyBuilder();
        body.TextBody = emailBodyTxt;
        body.HtmlBody = emailBodyHtml;
        
        message.Body = body.ToMessageBody();
        
        try{
            await MailKit.IMailTransportExtensions.SendAsync(_smtp, message);
        }catch(MailKit.Net.Smtp.SmtpCommandException)
        {
            Console.WriteLine("Corrija o email do destinatário");
        }

    }
    public async Task DisconnectEmail(){
        await _smtp.DisconnectAsync(true);
    }
}