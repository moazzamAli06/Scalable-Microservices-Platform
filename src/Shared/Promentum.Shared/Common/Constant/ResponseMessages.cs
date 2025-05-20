using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Common.Constant
{
    public static class ResponseMessages
    {
        public const string ErrorSearchUser = "Users not found";
        public const string UserNotFound = "User not found";
        public const string UserCreatedSuccessfully = "User created successfully";
        public const string UserUpdatedSuccessfully = "User updated successfully";
        public const string UserDeletedSuccessfully = "User deleted successfully";
        public const string UserGetSuccessfully = "User retrieved successfully";
        public const string ErrorGetUser = "Error retrieving users";
        public const string ErrorCreatingUser = "Error creating user";
        public const string ErrorUpdatingUser = "Error updating user";
        public const string ErrorDeletingUser = "Error deleting user";
        public const string ErrorUserIdMissmatch = "User ID mismatch";

        public const string CompanyCreatedSuccessfully = "Company created successfully";
        public const string CompanyGetSuccessfully = "Company retrieved successfully";
        public const string ErrorGetCompany = "Error retrieving company";
        public const string CompanyUpdatedSuccessfully = "Company updated successfully";
        public const string ErrorCompanyNotFound = "Company not found";
        public const string ErrorUpdatingCompany = "Error updating company";
        // Add more messages as needed
    }
}
