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

            return plan switch
            {
                var r when r.Equals(EntrepreneurFree, StringComparison.OrdinalIgnoreCase) => EntrepreneurFree,
                var r when r.Equals(EntrepreneurEssential, StringComparison.OrdinalIgnoreCase) => EntrepreneurEssential,
                var r when r.Equals(EntrepreneurAdvanced, StringComparison.OrdinalIgnoreCase) => EntrepreneurAdvanced,
                var r when r.Equals(EntrepreneurExtensive, StringComparison.OrdinalIgnoreCase) => EntrepreneurExtensive,
                var r when r.Equals(Investor, StringComparison.OrdinalIgnoreCase) => Investor,
                var r when r.Equals(BusinessPartner, StringComparison.OrdinalIgnoreCase) => BusinessPartner,
                var r when r.Equals(Advisor, StringComparison.OrdinalIgnoreCase) => Advisor,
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
