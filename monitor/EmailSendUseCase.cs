namespace Monitor;

using MailKit.Net.Smtp;
using MailKit.Security;
using MailKit;

public class EmailSendUseCase
{
    private readonly string _host;
    private readonly string _appPassWord;
    private readonly string _recipient;
    private SmtpClient _smtp;

    public EmailSendUseCase(string host, string appPassWord, string recipient){
        _host = host;
        _appPassWord = appPassWord;
        _recipient = recipient;
        _smtp = new SmtpClient();
        await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(_host, _appPassWord);
    }

    public sendEmail(string emailSubject, string emailBody){
        MimeMessage message = new MimeMessage();
        message.From.Add(new MailBoxAddress("Monitor de ações", _host));
        message.To.Add(new MailBoxAddress("Destinatário", _recipient));
        message.Subject();
        
        body = new BodyBuilder()
        body.TextBody = "";
        body.HttpBody = "";
        
        message.Body = body.TextBody();
        
        await _smtp.SendAsync(message);

    }
    public disconnectEmail(){
        await _smtp.DisconnectAsync(true);
    }
}