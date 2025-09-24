using JWTWebApi.Dtos.UserDto;

namespace JWTWebApi.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<UserResponseDto>> GetAllAsync();
        Task<UserResponseDto> CreateAsync(UserCreateDto createDto);
        Task<UserResponseDto> UpdateAsync(int id ,UserUpdateDto updateDto);
        Task DeleteAsync(int id);
        Task<bool> ExistsByEmailAsync(string email);
        Task<UserResponseDto?> GetByEmailAsync(string email);
        Task<bool> ValidateCredentialsAsync(string email, string password);
    }
}
