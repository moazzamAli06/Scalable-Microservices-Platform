using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Security;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.Common.Setting;

namespace Promentum.Shared.utility
{
    public class SmtpService : IMailManagerService
    {
        private readonly MailSettings _mailSettings;

        public SmtpService(IOptions<MailSettings> mailSettings)
        {
            _mailSettings = mailSettings.Value;
        }

        public async Task<bool> SendEmailAsync(MailRequest mailRequest)
        {
            try
            {
                NetworkCredential NetworkCred = new NetworkCredential(_mailSettings.SmtpUser, _mailSettings.SmtpPassword);

                using (MailMessage mm = new MailMessage(string.IsNullOrEmpty(mailRequest.fromEmail) ? _mailSettings.EmailFrom : mailRequest.fromEmail, mailRequest.recipientEmail))
                {
                    mm.Subject = mailRequest.Subject;
                    mm.Body = mailRequest.Body;
                    mm.IsBodyHtml = true;
                    using (SmtpClient smtp = new SmtpClient())
                    {
                        smtp.Host = _mailSettings.SmtpHost;
                        smtp.EnableSsl = true;
                        smtp.UseDefaultCredentials = false;

                        smtp.Port = 587;

                        smtp.Credentials = NetworkCred;
                        smtp.Send(mm);

                    }

                }
                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> SendEmailMultipleRecipientsAsync(MailMultipleRecipientsRequest mailRequest)
        {
            try
            {
                // create message
                var email = new MimeMessage
                {
                    Sender = MailboxAddress.Parse(_mailSettings.EmailFrom)
                };
                foreach (var mailTo in mailRequest.ToEmail)
                {
                    NetworkCredential NetworkCred = new NetworkCredential(_mailSettings.SmtpUser, _mailSettings.SmtpPassword);

                    using (MailMessage mm = new MailMessage(_mailSettings.EmailFrom, mailTo))
                    {
                        mm.Subject = mailRequest.Subject;
                        mm.Body = mailRequest.Body;
                        mm.IsBodyHtml = false;
                        using (SmtpClient smtp = new SmtpClient())
                        {
                            smtp.Host = _mailSettings.SmtpHost;
                            smtp.EnableSsl = true;
                            smtp.UseDefaultCredentials = true;

                            smtp.Port = 587;

                            smtp.Credentials = NetworkCred;
                            smtp.Send(mm);
                        }

                    }

                }
                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }

    public class MailRequest
    {
        public string recipientEmail { get; set; }
        public string recipientName { get; set; }
        public string templateName { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public Dictionary<string, string> templateContent { get; set; }
        public string fromEmail { get; set; }
        public string fromName { get; set; }
    }
    public class MailMultipleRecipientsRequest
    {
        public List<string> ToEmail { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}
