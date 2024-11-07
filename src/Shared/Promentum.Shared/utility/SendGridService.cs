using Microsoft.Extensions.Options;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.Common.Setting;
using SendGrid.Helpers.Mail;
using SendGrid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.utility
{
    public class SendGridService : IMailManagerService
    {
        private readonly Common.Setting.MailSettings _mailSettings;

        public SendGridService(IOptions<Common.Setting.MailSettings> mailSettings)
        {
            _mailSettings = mailSettings.Value;
        }
        public async Task<bool> SendEmailAsync(MailRequest mailRequest)
        {
            try
            {
                var client = new SendGridClient(_mailSettings.ApiKey);
                var fromEmail = string.IsNullOrEmpty(mailRequest.fromEmail) ? _mailSettings.EmailFrom : mailRequest.fromEmail;

                var from = new EmailAddress(fromEmail, _mailSettings.EmailFrom);
                var to = new EmailAddress(mailRequest.recipientEmail);
                var subject = mailRequest.Subject;
                var plainTextContent = mailRequest.Body; // Add a plain text version if required
                var htmlContent = mailRequest.Body;

                var message = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
                var response = await client.SendEmailAsync(message);

                return response.StatusCode == System.Net.HttpStatusCode.OK || response.StatusCode == System.Net.HttpStatusCode.Accepted;
            }
            catch (Exception ex)
            {
                // Log or handle the exception as needed
                throw;
            }
        }
    }
}
