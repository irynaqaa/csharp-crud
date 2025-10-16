using System.Threading.Tasks;
using MyApp.Models;

namespace MyApp.Services
{
    public interface IUserService
    {
        Task<Result> RegisterUserAsync(RegisterDto registerDto);
        Task<Result> LoginUserAsync(LoginDto loginDto);
        Task<Result> ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
    }
}