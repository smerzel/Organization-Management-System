using BO;
using System;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows;

namespace PL.Helpers
{
    public static class EmailHelper
    {
        public static void SendEmailToVolunteer(BO.Volunteer volunteer, string subject, string htmlContent)
        {
            if (volunteer == null || string.IsNullOrWhiteSpace(volunteer.Email))
            {
                MessageBox.Show("לא נמצא מתנדב או שאין לו כתובת מייל", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string emailUser = System.Configuration.ConfigurationManager.AppSettings["EmailUser"];
                string emailPassword = System.Configuration.ConfigurationManager.AppSettings["EmailPassword"];

                var message = new MailMessage();
                message.From = new MailAddress(emailUser, "Guardians Organization", Encoding.UTF8);
                message.To.Add(new MailAddress(volunteer.Email));
                message.Subject = subject;

                string imageContentId = "logoImage";

                string htmlBody = $@"
                    <html>
                    <body>
                        <h2>שלום {volunteer.FullName},</h2>
                        {htmlContent}
                        <br />
                        <img src=""cid:{imageContentId}"" alt=""Logo"" width=""200""/>
                    </body>
                    </html>";

                var htmlView = AlternateView.CreateAlternateViewFromString(htmlBody, Encoding.UTF8, "text/html");

                string logoPath = @"C:\Users\משתמש\source\repos\dotnet5785_6783_6916\PL\Resources\logo.png";
                var linkedLogo = new LinkedResource(logoPath, "image/png")
                {
                    ContentId = imageContentId,
                    TransferEncoding = System.Net.Mime.TransferEncoding.Base64
                };

                htmlView.LinkedResources.Add(linkedLogo);
                message.AlternateViews.Add(htmlView);
                message.IsBodyHtml = true;

                using (var client = new SmtpClient("smtp.gmail.com", 587))
                {
                    client.Credentials = new NetworkCredential(emailUser, emailPassword);
                    client.EnableSsl = true;
                    client.Send(message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("אירעה שגיאה בשליחת המייל: " + ex.Message, "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
