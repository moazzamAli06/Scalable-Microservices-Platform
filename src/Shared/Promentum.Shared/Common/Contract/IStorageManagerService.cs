using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Common.Contract
{
    public interface IStorageManagerService
    {
        public Task<string> UploadImageAndGetUrl(IFormFile imageToUpload);
        public Task<string> UpdateImageAndGetUrl(string url, IFormFile imageToUpload);
        public Task<bool> DeleteImage(string url);
        public Task<string> UploadImageBase64(string imagebase64, string fileName, string contentType);
    }
}
