using Promentum.Shared.utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Common.Contract
{
    public interface IMailManagerService
    {
        Task<bool> SendEmailAsync(MailRequest mailRequest);

        //Task SendEmailMultipleRecipientsAsync(MailMultipleRecipientsRequest mailRequest);
    }
}
