using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Settings
{
    public class StorageSettings
    {
        public string AccessKeyId { get; set; }
        public string SecretAccessKey { get; set; }
        public string ServiceURL { get; set; }
        public string BucketName { get; set; }
        public string Region { get; set; }
    }
}
