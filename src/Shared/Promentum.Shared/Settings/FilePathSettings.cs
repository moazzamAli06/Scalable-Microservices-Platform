using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Settings
{
    public class FilePathSettings
    {
        // Paths for user profile images
        public static string GetUserProfileImagePath(string userId, string imageName)
        {
            // Generate a unique file name
            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageName);
            return $"{userId}/user-profile-images/{uniqueFileName}";
        }

        // Paths for company profile images
        public static string GetCompanyProfileImagePath(string userId, string companyId, string imageName)
        {
            // Generate a unique file name
            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageName);
            return $"{userId}/company-profile-images/{companyId}/{uniqueFileName}";
        }

        // Paths for interest images
        public static string GetInterestImagePath(string interestId, string imageName)
        {
            // Generate a unique file name
            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageName);
            return $"interests-images/{interestId}/{uniqueFileName}";
        }

        // Paths for documents
        public static string GetUserDocumentPath(string userId, string documentName)
        {
            // Generate a unique file name
            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(documentName);
            return $"{userId}/documents/{uniqueFileName}";
        }
    }
}
