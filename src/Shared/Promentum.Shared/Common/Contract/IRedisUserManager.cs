using Promentum.Shared.utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Common.Contract
{
    public interface IRedisUserManager
    {
        Task<List<UserDto>> GetAllUsersAsync();
        Task SaveAllUsersAsync(IEnumerable<UserDto> users);
        Task SaveUserAsync(UserDto user);
        Task<UserDto?> GetUserAsync(Guid userId);
        Task UpdateUserAsync(UserDto user);
        Task DeleteUserAsync(Guid userId);
    }
}
