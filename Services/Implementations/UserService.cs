using JWTWebApi.Dtos.UserDto;
using JWTWebApi.Models;
using JWTWebApi.Data.Repositories.Interfaces;
using JWTWebApi.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using System.Security.Claims;


namespace JWTWebApi.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserService(IUserRepository userRepository, IHttpContextAccessor httpContextAccessor)
        {
            _userRepository = userRepository;
            _httpContextAccessor = httpContextAccessor;
        }


        public async Task<UserResponseDto> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {id} not found");

            return MapToResponseDto(user);
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(MapToResponseDto);
        }

        public async Task<UserResponseDto> CreateAsync(UserCreateDto createDto)
        {
            if (await _userRepository.ExistsAsync(u => u.Email == createDto.Email))
                throw new InvalidOperationException("Email already exists");

            var user = new User
            {
                FirstName = createDto.FirstName,
                LastName = createDto.LastName,
                Email = createDto.Email,
                PasswordHash = HashPassword(createDto.Password),
                PhoneNumber = createDto.PhoneNumber,
                Address = createDto.Address
            };

            await _userRepository.AddAsync(user);
            return MapToResponseDto(user);
        }

        public async Task<UserResponseDto> UpdateAsync(int id, UserUpdateDto updateDto)
        {

            var userIdString = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
                throw new UnauthorizedAccessException("User is not authenticated or invalid user ID");


            if(id== userId){
                var user = await _userRepository.GetByIdAsync(userId);

                if (user == null)
                    throw new KeyNotFoundException($"User with ID {userId} not found");

                if (!string.IsNullOrEmpty(updateDto.Email) && updateDto.Email != user.Email)
                {
                    if (await _userRepository.ExistsAsync(u => u.Email == updateDto.Email))
                        throw new InvalidOperationException("Email already exists");
                    user.Email = updateDto.Email;
                }

                if (!string.IsNullOrEmpty(updateDto.FirstName))
                    user.FirstName = updateDto.FirstName;
                if (!string.IsNullOrEmpty(updateDto.LastName))
                    user.LastName = updateDto.LastName;
                if (!string.IsNullOrEmpty(updateDto.PhoneNumber))
                    user.PhoneNumber = updateDto.PhoneNumber;
                if (!string.IsNullOrEmpty(updateDto.Address))
                    user.Address = updateDto.Address;

                user.UpdatedAt = DateTime.UtcNow;
                await _userRepository.UpdateAsync(user);
                return MapToResponseDto(user);
            }
            else{
                throw new UnauthorizedAccessException("You can only update your own profile.");
            }
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {id} not found");

            await _userRepository.DeleteAsync(user);
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _userRepository.ExistsAsync(u => u.Email == email);
        }

        public async Task<UserResponseDto?> GetByEmailAsync(string email)
        {
            var user = await _userRepository.FindAsync(u => u.Email == email);
            return user.FirstOrDefault() != null ? MapToResponseDto(user.First()) : null;
        }

        public async Task<bool> ValidateCredentialsAsync(string email, string password)
        {
            var user = (await _userRepository.FindAsync(u => u.Email == email)).FirstOrDefault();
            if (user == null)
                return false;

            return user.PasswordHash == HashPassword(password);
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        private static UserResponseDto MapToResponseDto(User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                IsActive = user.IsActive
            };
        }
    }
}
