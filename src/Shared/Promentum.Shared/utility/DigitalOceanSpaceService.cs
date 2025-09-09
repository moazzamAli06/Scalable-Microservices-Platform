using Amazon.S3.Model;
using Amazon.S3;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Promentum.Shared.Settings;
using Promentum.Shared.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Promentum.Shared.Common.Contract;
using System.Text.Json;
using Amazon;

namespace Promentum.Shared.utility
{
    public class DigitalOceanSpaceService : IStorageManagerService, ITranslationManagerService
    {
        private readonly StorageSettings _storageSettings;
        private readonly IAmazonS3 _s3Client;
        private const string TRANSLATION_FILE_PATH = "translations/translation.json";

        public DigitalOceanSpaceService(IOptions<StorageSettings> awsStorageOptions)
        {
            _storageSettings = awsStorageOptions.Value;
            var config = new AmazonS3Config
            {

                RegionEndpoint = RegionEndpoint.GetBySystemName(_storageSettings.Region),
                ServiceURL = _storageSettings.ServiceURL,  // Set to DigitalOcean endpoint
                ForcePathStyle = true // Required for DigitalOcean Spaces
            };
            // Initialize the Amazon S3 client with AWS credentials and region
            _s3Client = new AmazonS3Client(_storageSettings.AccessKeyId, _storageSettings.SecretAccessKey, config);
        }

        public async Task<string> UploadImageAndGetUrl(IFormFile imageToUpload, string imagePath)
        {
            try
            {
                string bucketName = _storageSettings.BucketName; // Replace with your S3 bucket name

                // Upload image to space
                var request = new PutObjectRequest
                {
                    BucketName = bucketName,
                    Key = imagePath,
                    InputStream = imageToUpload.OpenReadStream(),
                    ContentType = imageToUpload.ContentType,
                    CannedACL = S3CannedACL.PublicRead // Optional: makes the file publicly accessible
                };

                var response = await _s3Client.PutObjectAsync(request);

                // Generate the URL of the uploaded image
                string imageUrl = $"{_storageSettings.ServiceURL}/{bucketName}/{imagePath}";

                return response.HttpStatusCode == System.Net.HttpStatusCode.OK ? imageUrl : null;
            }
            catch (Exception ex)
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

        public async Task<string> UploadImageBase64(string imagebase64, string fileName, string imagePath, string contentType)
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
                    Key = imagePath,
                    InputStream = new MemoryStream(imageBytes),
                    ContentType = contentType
                };

                await _s3Client.PutObjectAsync(request);

                // Generate the URL of the uploaded image
                string imageUrl = $"https://{bucketName}.s3.amazonaws.com/{imagePath}";

                return imageUrl;
            }
            catch (AmazonS3Exception ex)
            {
                Console.WriteLine($"Error uploading base64 image to S3: {ex.Message}");
                return null;
            }
        }

        // Translation management methods
        public async Task<List<TranslationDto>> GetTranslationsAsync()
        {
            try
            {
                string bucketName = _storageSettings.BucketName;
                var request = new GetObjectRequest
                {
                    BucketName = bucketName,
                    Key = TRANSLATION_FILE_PATH
                };

                using var response = await _s3Client.GetObjectAsync(request);
                using var stream = response.ResponseStream;
                using var reader = new StreamReader(stream);
                var jsonContent = await reader.ReadToEndAsync();
                var translations = JsonSerializer.Deserialize<List<TranslationDto>>(jsonContent);
                
                return translations ?? new List<TranslationDto>();
            }
            catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return new List<TranslationDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting translations: {ex.Message}");
                return new List<TranslationDto>();
            }
        }

        public async Task<bool> SaveTranslationsAsync(TranslationDto translation)
        {
            try
            {
                var translations = await GetTranslationsAsync();
                translations.Add(translation);

                var jsonContent = JsonSerializer.Serialize(translations);
                var request = new PutObjectRequest
                {
                    BucketName = _storageSettings.BucketName,
                    Key = TRANSLATION_FILE_PATH,
                    InputStream = new MemoryStream(Encoding.UTF8.GetBytes(jsonContent)),
                    ContentType = "application/json",
                    CannedACL = S3CannedACL.PublicRead
                };

                var response = await _s3Client.PutObjectAsync(request);
                return response.HttpStatusCode == System.Net.HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating translation: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SaveTranslationsAsync(List<TranslationDto> translations)
        {
            try
            {
                // Overwrite the existing translation file with the provided list
                var jsonContent = JsonSerializer.Serialize(translations);
                var request = new PutObjectRequest
                {
                    BucketName = _storageSettings.BucketName,
                    Key = TRANSLATION_FILE_PATH,
                    InputStream = new MemoryStream(Encoding.UTF8.GetBytes(jsonContent)),
                    ContentType = "application/json",
                    CannedACL = S3CannedACL.PublicRead
                };

                var response = await _s3Client.PutObjectAsync(request);
                return response.HttpStatusCode == System.Net.HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating translations: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateTranslationAsync(TranslationDto translation)
        {
            try
            {
                var translations = await GetTranslationsAsync();
                var existingTranslation = translations.FirstOrDefault(t => t.Id == translation.Id);
                
                if (existingTranslation == null)
                    return false;

                translations.Remove(existingTranslation);
                translations.Add(translation);

                var jsonContent = JsonSerializer.Serialize(translations);
                var request = new PutObjectRequest
                {
                    BucketName = _storageSettings.BucketName,
                    Key = TRANSLATION_FILE_PATH,
                    InputStream = new MemoryStream(Encoding.UTF8.GetBytes(jsonContent)),
                    ContentType = "application/json",
                    CannedACL = S3CannedACL.PublicRead
                };

                var response = await _s3Client.PutObjectAsync(request);
                return response.HttpStatusCode == System.Net.HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating translation: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteTranslationAsync(int translationId)
        {
            try
            {
                var translations = await GetTranslationsAsync();
                var translationToRemove = translations.FirstOrDefault(t => t.Id == translationId);
                
                if (translationToRemove == null)
                    return false;

                translations.Remove(translationToRemove);

                var jsonContent = JsonSerializer.Serialize(translations);
                var request = new PutObjectRequest
                {
                    BucketName = _storageSettings.BucketName,
                    Key = TRANSLATION_FILE_PATH,
                    InputStream = new MemoryStream(Encoding.UTF8.GetBytes(jsonContent)),
                    ContentType = "application/json",
                    CannedACL = S3CannedACL.PublicRead
                };

                var response = await _s3Client.PutObjectAsync(request);
                return response.HttpStatusCode == System.Net.HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting translation: {ex.Message}");
                return false;
            }
        }
    }
}
