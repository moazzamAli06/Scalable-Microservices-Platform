using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Promentum.Shared.Settings
{
    public static class Permission
    {
        [JsonPropertyName("Root")]
        public static Root root { get; set; }

        static Permission()
        {
            var jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "roles_policies.json");

            if (!File.Exists(jsonFilePath))
                throw new FileNotFoundException("Roles policies file not found.");

            var jsonContent = File.ReadAllText(jsonFilePath);

            root = JsonConvert.DeserializeObject<Root>(jsonContent);
        }
        public static Dictionary<string, Dictionary<string, List<string>>> GetRoles()
        {
            return root.UserLevelPermissions.Roles;
        }
        public static List<ModulePermissions> GetApplicationPermissions()
        {
            return root.ApplicationLevelPermissions;
        }
    }
    public class Root
    {
        [JsonPropertyName("UserLevelPermissions")]
        public UserLevelPermissions UserLevelPermissions { get; set; }

        [JsonPropertyName("ApplicationLevelPermissions")]
        public List<ModulePermissions> ApplicationLevelPermissions { get; set; }
    }
    public class UserLevelPermissions
    {
        [JsonPropertyName("Roles")]
        public Dictionary<string, Dictionary<string, List<string>>> Roles { get; set; }
    }

    public class ModulePermissions
    {
        [JsonPropertyName("Module")]
        public string Module { get; set; }

        [JsonPropertyName("Permissions")]
        public List<string> Permissions { get; set; }
    }
}
