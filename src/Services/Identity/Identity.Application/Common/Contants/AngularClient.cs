using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Application.Common.Contants
{
    public static class AngularClient
    {
        public const string EmailConfirmedReturnUrl = "/account/ConfirmEmail";
        public const string ResetPasswordUrl = "/account/ResetPassword";
        public const string SetPasswordUrl = "/onboarding/set-password";
    }
}
