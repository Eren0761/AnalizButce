using System.Net;
using System.Net.Mail;

namespace AnalizButce.Helpers
{
    public class EmailHelper
    {
        public static bool SendVerificationCode(string toEmail, string code, string senderEmail, string senderPassword, string emailType = "Register")
        {
            try
            {
                string title = "Güvenlik Doğrulama Kodunuz";
                string colorMain = "#4e73df"; 
                string colorDark = "#224abe";
                string message = "İşleminizi tamamlamak için doğrulama kodunuz:";

                if (emailType == "ForgotPassword")
                {
                    title = "Şifre Sıfırlama Doğrulaması";
                    colorMain = "#1cc88a"; 
                    colorDark = "#13855c";
                    message = "Şifrenizi değiştirmek için doğrulama kodunuz:";
                }
                else if (emailType == "PendingEmail")
                {
                    title = "Yeni E-Posta Onay Kodunuz";
                    colorMain = "#fd7e14"; 
                    colorDark = "#d35400";
                    message = "E-posta adresinizi güncellemek için doğrulama kodunuz:";
                }

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(senderEmail, "Analiz Bütçe Güvenlik");
                mail.To.Add(toEmail);
                mail.Subject = title;
                mail.Body = $"<div style='font-family:Arial, sans-serif; padding:30px; text-align:center; background-color:#f8f9fc; border-radius:10px;'>" +
                            $"<h2 style='color:{colorDark};'>{title}</h2>" +
                            $"<p style='color:#555; font-size:16px;'>{message}</p>" +
                            $"<h1 style='color:{colorMain}; font-size:32px; letter-spacing: 5px; background-color:#fff; padding:15px; border-radius:8px; display:inline-block; border:1px solid #e3e6f0;'>{code}</h1>" +
                            $"<p style='color:#888; font-size:12px; margin-top:20px;'>Bu kodu kimseyle paylaşmayın. Kodu siz talep etmediyseniz bu e-postayı dikkate almayın.</p></div>";
                mail.IsBodyHtml = true;

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(senderEmail, senderPassword);
                smtp.EnableSsl = true;
                smtp.Send(mail);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}