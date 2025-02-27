using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Persistence.Seeds
{
    public enum Constant
    {
        Permission
    }
    public static class UserRoles
    {
        public const string SuperAdmin = "Promentum";
        public const string GlobalAdmin = "Admin";
        public const string EntrepreneurFree = "Entrepreneur-free";
        public const string EntrepreneurEssential = "Entrepreneur-Essential";
        public const string EntrepreneurAdvanced = "Entrepreneur-Advanced";
        public const string EntrepreneurExtensive = "Entrepreneur-Extensive";
        public const string Investor = "Investor";
        public const string BusinessPartner = "BusinessPartner";
        public const string Advisor = "Advisor";

        public static string GetUserRoleBasedOnSelectedPlan(string plan)
        {
            if (string.IsNullOrEmpty(plan))
            {
                throw new ArgumentException("Plan cannot be null or empty", nameof(plan));
            }

            var role = plan.Split('-').FirstOrDefault();

            return role switch
            {
                var r when r == nameof(EntrepreneurFree).ToLowerInvariant() => nameof(EntrepreneurFree),
                var r when r == nameof(EntrepreneurEssential).ToLowerInvariant() => nameof(EntrepreneurEssential),
                var r when r == nameof(EntrepreneurAdvanced).ToLowerInvariant() => nameof(EntrepreneurAdvanced),
                var r when r == nameof(EntrepreneurExtensive).ToLowerInvariant() => nameof(EntrepreneurExtensive),
                var r when r == nameof(Investor).ToLowerInvariant() => nameof(Investor),
                var r when r == nameof(BusinessPartner).ToLowerInvariant() => nameof(BusinessPartner),
                var r when r == nameof(Advisor).ToLowerInvariant() => nameof(Advisor),
                _ => throw new KeyNotFoundException($"No role found for the plan: {plan}"),
            };
        }
    }
    public static class AngularClientConstants
    {
        public const string EmailConfirmedReturnUrl = "/onboarding/email-confirmed";
        public const string ResetPasswordUrl = "/auth/forget-password";
        public const string SetPasswordUrl = "/onboarding/set-password";
    }
}
