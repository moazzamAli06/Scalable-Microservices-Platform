using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.utility
{
    public class AWSStorageManagerService : IStorageManagerService
    {
        private readonly StorageSettings _storageSettings;
        private readonly IAmazonS3 _s3Client;

        public AWSStorageManagerService(IOptions<StorageSettings> awsStorageOptions)
        {
            _storageSettings = awsStorageOptions.Value;
            // Initialize the Amazon S3 client with AWS credentials and region
            _s3Client = new AmazonS3Client(_storageSettings.AccessKeyId, _storageSettings.SecretAccessKey, RegionEndpoint.GetBySystemName(_storageSettings.Region));
        }

        public async Task<string> UploadImageAndGetUrl(IFormFile imageToUpload, string folderPath)
        {
            try
            {
                string bucketName = _storageSettings.BucketName; // Replace with your S3 bucket name

                // Generate a unique file name
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageToUpload.FileName);

                // Upload image to S3
                var request = new PutObjectRequest
                {
                    BucketName = bucketName,
                    Key = fileName,
                    InputStream = imageToUpload.OpenReadStream(),
                    ContentType = imageToUpload.ContentType,
                    CannedACL = S3CannedACL.PublicRead // Optional: makes the file publicly accessible
                };

                var response = await _s3Client.PutObjectAsync(request);

                // Generate the URL of the uploaded image
                string imageUrl = $"https://{bucketName}.{_storageSettings.ServiceURL}/{fileName}";

                return response.HttpStatusCode == System.Net.HttpStatusCode.OK ? imageUrl : null;
            }
            catch (AmazonS3Exception ex)
            {
                Console.WriteLine($"Error uploading image to S3: {ex.Message}");
                return null;
            }
        }

        public async Task<string> UpdateImageAndGetUrl(string url, IFormFile imageToUpload, string folderPath)
        {
            try
            {
                // Delete the old image
                await DeleteImage(url);

                // Upload the new image
                return await UploadImageAndGetUrl(imageToUpload, folderPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating image: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> DeleteImage(string url)
        {
            try
            {
                Uri uri = new Uri(url);
                string bucketName = _storageSettings.BucketName;
                string keyName = uri.AbsolutePath.TrimStart('/');

                var request = new DeleteObjectRequest
                {
                    BucketName = bucketName,
                    Key = keyName
                };

                await _s3Client.DeleteObjectAsync(request);

                return true;
            }
            catch (AmazonS3Exception ex)
            {
                Console.WriteLine($"Error deleting image from S3: {ex.Message}");
                return false;
            }
        }

        public async Task<string> UploadImageBase64(string imagebase64, string fileName, string folderPath, string contentType)
        {
            try
            {
                string bucketName = _storageSettings.BucketName; // Replace with your S3 bucket name

                // Convert base64 string to byte array
                byte[] imageBytes = Convert.FromBase64String(imagebase64);

                // Upload image to S3
                var request = new PutObjectRequest
                {
                    BucketName = bucketName,
                    Key = fileName,
                    InputStream = new MemoryStream(imageBytes),
                    ContentType = contentType
                };

                await _s3Client.PutObjectAsync(request);

                // Generate the URL of the uploaded image
                string imageUrl = $"https://{bucketName}.s3.amazonaws.com/{fileName}";

                return imageUrl;
            }
            catch (AmazonS3Exception ex)
            {
                Console.WriteLine($"Error uploading base64 image to S3: {ex.Message}");
                return null;
            }
        }
    }
}
