using ChildApp_BRD.DTOs;
using System.Threading.Tasks;

namespace ChildApp_BRD.Interfaces
{
    public interface IAccountService
    {
    Task<(LoginResponseDto?, string?)> LoginAsync(LoginRequestDto request);
        Task<InitiateRegistrationResponseDto> InitiateRegistrationAsync(InitiateRegistrationRequestDto request);
        Task<(UserDto?, string?)> CompleteRegistrationAsync(CompleteRegistrationRequestDto request);
        Task<(UserDto?, string?)> RegisterAsync(RegisterRequestDto request);
        Task<string?> ChangePasswordAsync(int userId, ChangePasswordRequestDto request);
        Task<(UserDto?, string?)> GetProfileAsync(int userId);
        Task<bool> MakeUserAdminAsync(string username);
        Task<object> DebugRoleMenuDataAsync();
    }
}
