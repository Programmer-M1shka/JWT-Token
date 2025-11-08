using System.Net;
using System.Net.Mail;

namespace WebApplication17.Mails;

public class EmailSender
{
    public void sendMail(string to, string subject, string content)
    {
        SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);

        smtpClient.EnableSsl = true;
        smtpClient.UseDefaultCredentials = false;

        smtpClient.Credentials = new NetworkCredential("lashakakashvili114@gmail.com", "rfwx sjhw zxes awer"); // update your SMTP Sender credentials to use
        MailMessage mailMessage = new MailMessage();
        mailMessage.From = new MailAddress("lashakakashvili114@gmail.com");

        mailMessage.To.Add(to);
        mailMessage.Subject = subject;
        mailMessage.Body = content;
        mailMessage.IsBodyHtml = true;

        smtpClient.Send(mailMessage);
    }
}
