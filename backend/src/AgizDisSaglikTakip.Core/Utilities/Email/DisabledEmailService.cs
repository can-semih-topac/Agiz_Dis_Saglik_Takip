namespace AgizDisSaglikTakip.Core.Utilities.Email;

// Demo modunda kullanılıyor: ücretsiz barındırma SMTP portlarını engellediği için gerçek gönderim
// denemesi isteği zaman aşımına kadar bekletirdi. Hemen hata fırlatıyoruz — çağıran servisler
// e-posta hatasını zaten yakalayıp kullanıcıya uygun yanıtı veriyor.
public class DisabledEmailService : IEmailService
{
    public Task SendHtmlEmailAsync(string toEmail, string subject, string htmlBody) =>
        SendAsync(new EmailMessage { ToEmail = toEmail, Subject = subject, HtmlBody = htmlBody });

    public Task SendAsync(EmailMessage email) =>
        Task.FromException(new InvalidOperationException("Demo modunda e-posta gönderimi kapalı."));
}
