using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using VideoGameCharacterApi.Data;
using VideoGameCharacterApi.Dtos;
using VideoGameCharacterApi.Models;
using VideoGameCharacterApi.Services.Interfaces;

namespace VideoGameCharacterApi.Services
{
    public class AuthService(DapperContext context, IPasswordHasher<User> passwordHasher, IConfiguration config) : IAuthService
    {
        public async Task<AuthResponse> Login(CreateLoginRequest request)
        {
            using var connection = context.CreateConnection();

            // ambil data user berdasarkan email 
            var user = await connection.QueryFirstOrDefaultAsync<User>(
                "SP_GET_USER_DATA_BY_EMAIL",
                new { Email = request.Email },
                commandType: CommandType.StoredProcedure
            );

            //var sqlUser = "SELECT * FROM Users WHERE EMAIL = @Email";
            //var user = await connection.QueryFirstOrDefaultAsync<User>(sqlUser, new { Email = request.Email });

            if (user is null) return new AuthResponse
            {
                Success = false,
                Message = "Email tidak ditemukan!"
            };

            // verifikasi password
            var result = passwordHasher.VerifyHashedPassword(user, user.Password, request.Password);
            if (result == PasswordVerificationResult.Failed) return new AuthResponse
            {
                Success = false,
                Message = "Password salah!"
            };

            var jwtToken = CreateAccessToken(user);
            var refreshToken = GenerateRefreshToken(user.Id);

            // simpan RefreshToken ke Database menggunakan Dapper
            var sqlToken = await connection.ExecuteAsync(
                "SP_INSERT_REFRESH_TOKEN",
                new
                {
                    Token = refreshToken.Token,
                    UserId = user.Id,
                    //Created = refreshToken.Created,
                    //Expires = refreshToken.Expires,
                    //Revoked = refreshToken.Revoked,
                }
            );

            return new AuthResponse
            {
                Success = true,
                AccessToken = jwtToken,
                Message = refreshToken.Token
            };
        }

        public async Task<bool> Register(CreateRegisterRequest request)
        {
            using var connection = context.CreateConnection();

            var isEmailExisting = await connection.QueryFirstOrDefaultAsync<User>(
                "SP_GET_USER_DATA_BY_EMAIL",
                new { Email = request.Email },
                commandType: CommandType.StoredProcedure
            );

            if (isEmailExisting != null) return false;

            var newUser = new User
            {
                Email = request.Email,
            };

            newUser.Password = passwordHasher.HashPassword(newUser, request.Password);

            var sqlInserUser = await connection.ExecuteAsync(
                "SP_INSERT_NEW_USER",
                new 
                { 
                    Email = newUser.Email,
                    Password = newUser.Password
                }
            );

            return true;
        }

        public async Task<UserProfileResponse?> GetUserProfile(Guid userId)
        {
            using var connection = context.CreateConnection();

            var profileUser = await connection.QueryFirstOrDefaultAsync<UserProfileResponse>(
                "SP_GET_PROFILE_USER",
                new { idUser = userId }
            );

            if (profileUser is null) return null;

            return new UserProfileResponse(
                profileUser.Id,
                profileUser.Email,
                profileUser.Role,
                profileUser.Username,
                profileUser.Address,
                profileUser.PhotoUrl
            );
        }

        public async Task Logout(string refreshToken)
        {
            using var connection = context.CreateConnection();

            var tokenRecord = await connection.QuerySingleOrDefaultAsync(
                "SP_GET_REFRESH_TOKEN",
                new { refreshToken = refreshToken },
                commandType: CommandType.StoredProcedure
            );


            if (tokenRecord != null)
            {
                await connection.ExecuteAsync(
                    "SP_UPDATE_REVOKED_REFRESH_TOKEN",
                    new
                    {
                        refreshToken = refreshToken
                    }
                );
            }
        }

        public async Task<AuthResponse> RefreshToken(string token)
        {
            using var connection = context.CreateConnection();

            var tempRefreshToken = GenerateRefreshToken(Guid.Empty);

            var parameters = new 
            { 
                OldToken = token,
                NewToken = tempRefreshToken.Token
            };

            try
            {
                var user = await connection.QuerySingleOrDefaultAsync<User>(
                    "SP_REFRESH_USER_TOKEN",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                var newJwtToken = CreateAccessToken(user!);

                return new AuthResponse 
                { 
                    Success = true,
                    AccessToken = newJwtToken,
                    Message = tempRefreshToken.Token
                };

            }
            catch (SqlException ex)
            {
                if (ex.Message == "INVALID_TOKEN")
                {
                    return new AuthResponse { Success = false, Message = "Token tidak valid" };
                }
                if (ex.Message == "TOKEN_INACTIVE")
                {
                    return new AuthResponse { Success = false, Message = "Token sudah tidak aktif atau telah digunakan!" };
                }

                throw;
            }

        }

        public string CreateAccessToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private RefreshToken GenerateRefreshToken(Guid userId)
        {
            return new RefreshToken
            {
                Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
                UserId = userId,
                //Expires = DateTime.UtcNow.AddDays(7), // token berlaku selama 7 hari
                //Created = DateTime.UtcNow,
            };
        } 
    }
}
