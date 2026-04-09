using ECommerceAPI.DTOs;
using ECommerceAPI.Entities;
using ECommerceAPI.Helpers;
using ECommerceAPI.Repositories.Interfaces;
using ECommerceAPI.Services.Interfaces;

namespace ECommerceAPI.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly JwtHelper _jwtHelper;

        public AuthService( IUserRepository userRepository, IRoleRepository roleRepository, JwtHelper jwtHelper)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _jwtHelper = jwtHelper;
        }

        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            var existingUser = await _userRepository.GetByEmailAsync(dto.Email);
            if (existingUser != null)
                throw new Exception("User already exists");

            var role = await _roleRepository.GetByNameAsync("Customer");
            if (role == null)
                throw new Exception("Customer role not found");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = PasswordHelper.HashPassword(dto.Password),
                RoleId = role.Id
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return "User registered successfully";
        }

        public async Task<LoginResponseDTO> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);

            if (user == null)
                throw new Exception("User not found");

            var isValid = PasswordHelper.VerifyPassword(dto.Password, user.PasswordHash);

            if (!isValid)
                throw new Exception("Email or password is incorrect");

            var token = _jwtHelper.GenerateToken(user, user.Role.Name);

            return new LoginResponseDTO
            {
                Token = token,
                Email = user.Email,
                Role = user.Role.Name
            };
        }

        public async Task<string> ForgotPasswordAsync(ForgotPasswordDTO dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);

            if (user == null)
                throw new Exception("User not found");

            user.ResetPasswordToken = Guid.NewGuid().ToString();
            user.ResetPasswordTokenExpiry = DateTime.UtcNow.AddMinutes(15);

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

            return user.ResetPasswordToken;
        }

        public async Task<string> ResetPasswordAsync(ResetPasswordDTO dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);

            if (user == null)
                throw new Exception("User not found");

            if (user.ResetPasswordToken != dto.Token)
                throw new Exception("Invalid token");

            if (user.ResetPasswordTokenExpiry == null || user.ResetPasswordTokenExpiry < DateTime.UtcNow)
                throw new Exception("Token has expired");

            user.PasswordHash = PasswordHelper.HashPassword(dto.NewPassword);
            user.ResetPasswordToken = null;
            user.ResetPasswordTokenExpiry = null;

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

            return "Password has been reset successfully";
        }
    }
}
