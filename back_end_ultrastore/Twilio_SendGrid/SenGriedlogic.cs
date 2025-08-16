using System.Net;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;
public class SenGridlogic
{
    public readonly Sendgridsetting _sendgridsetting;
    public SenGridlogic(IOptions<Sendgridsetting> options)
    {
        _sendgridsetting = options.Value;
    }
public async Task<bool> GenCodeEmailandsendng(string emaluser, string confirmationLink)
{
    var makeConnceton = new SendGridClient(_sendgridsetting.API_Key);

    var from = new EmailAddress(_sendgridsetting.From_email, "UltraStore Support");
    var to = new EmailAddress(emaluser);
    var subject = "تأكيد بريدك الإلكتروني - UltraStore";
    var plainTextContent = $"مرحبًا، يرجى تأكيد بريدك الإلكتروني عبر الرابط التالي:\n{confirmationLink}";
    var htmlContent = $@"<p>مرحبًا،</p>
                         <p>يرجى تأكيد بريدك الإلكتروني عبر الضغط على الرابط التالي:</p>
                         <p><a href='{confirmationLink}'>تأكيد البريد</a></p>";

    var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
        Console.WriteLine("msg creyed:" + msg.From);
    var sendmsg = await makeConnceton.SendEmailAsync(msg);
               Console.WriteLine("msg s ennde:" + sendmsg.IsSuccessStatusCode);

    return ((int)sendmsg.StatusCode >= 200 && (int)sendmsg.StatusCode < 300);
}


}