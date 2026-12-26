using Microsoft.EntityFrameworkCore;
using Npgsql;
using Rasid.Data;
using Rasid.DTOs;
using Rasid.Entities;

namespace Rasid.Services
{
    public class AuthService
    {
        private readonly AppDbContext _db;
        private readonly TokenService _tokenService;

        public AuthService(AppDbContext db, TokenService tokenService)
        {
            _db = db;
            _tokenService = tokenService;
        }

        public async Task<RegisterResponse?> RegisterAsync(RegisterRequest request)
        {
            string email = request.Email.Trim().ToLowerInvariant();

            bool emailExists = await _db.Users.AnyAsync(u => u.Email == email);
            if (emailExists)
            {
                return null;
            }

            string hash = BCrypt.Net.BCrypt.EnhancedHashPassword(request.Password);
            User user = new User(request.FullName, email, hash);

            _db.Users.Add(user);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                PostgresException? pgError = ex.InnerException as PostgresException;

                if (pgError != null && pgError.SqlState == PostgresErrorCodes.UniqueViolation)
                {
                    return null;
                }

                throw;
            }

            return new RegisterResponse(user.Id, user.Wallet.Id, user.Email);
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            string email = request.Email.Trim().ToLowerInvariant();

            User? user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                return null;
            }

            bool passwordOk = BCrypt.Net.BCrypt.EnhancedVerify(request.Password, user.PasswordHash);
            if (!passwordOk)
            {
                return null;
            }

            LoginResponse response = new LoginResponse();
            response.Token = _tokenService.CreateToken(user);
            return response;
        }
    }
}