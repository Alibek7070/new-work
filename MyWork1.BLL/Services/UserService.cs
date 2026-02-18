using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MyWork1.BLL.Helpers;
using MyWork1.BLL.Services.IServices;
using MyWork1.DAL.Entities;
using MyWork1.DAL.Enum;
using MyWork1.DAL.Repositories.IRepositories;
using MyWork1.Shared.Dtos.UserDto;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MyWork1.BLL.Services
{
    public class UserService(IUserRepository userRepository, IConfiguration configuration) : IUserService
    {
        public async Task AssginUserRoleAsync(int userId, Role role)
        {
            var user = await userRepository.GetAllAsync();
            var userFiler = user.Where(user => user.Id == userId).FirstOrDefault();
            if (userFiler == null)
            {
                throw new Exception("bu user mavjud emas");
            }
            userFiler.Role = role;
            await userRepository.UpdateAsync(userFiler);
        }

        public async Task<ResultLoginDto> LoginAsync(LoginDto dto)
        {
            var user = await userRepository.GetAllAsync();
            var userfilter = user.Where(x => x.Email == dto.Email).FirstOrDefault();
            if (userfilter != null)
            {
                var hashPassword = PasswordHelper.Verify(dto.Password, userfilter.Password);
                if (!hashPassword)
                    throw new Exception("Parol yoki Login notug'ri");

                var token = GenerateUserToken(userfilter);

                return new ResultLoginDto()
                {
                    Id = userfilter.Id,
                    Token = token,
                    Name = userfilter.FirstName + " " + userfilter.LastName,
                };
            }

            throw new Exception("Parol yoki Login notug'ri");
        }

        public async Task<GetUserDto> RegisterAsync(RegisterDto userDto)
        {
            var user = await userRepository.GetAllAsync();
            var filerUser = user.Where(e => e.Email == userDto.Email).FirstOrDefault();
            if (filerUser != null)
            {
                throw new Exception("bunaqa user mavjud");
            }

            var userDtow = new User()
            {
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                Email = userDto.Email,
                UserName = userDto.UserName,
                Password = PasswordHelper.Hash(userDto.Password),
            };

            var mapUser = await userRepository.CreateAsync(userDtow);
            return new GetUserDto()
            {
                Email = mapUser.Email,
                FirstName = mapUser.FirstName,
                LastName = mapUser.LastName,
                UserName = mapUser.UserName,
            };

        }

        private string GenerateUserToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenKey = Encoding.UTF8.GetBytes(configuration["JWT:Key"]);

            var tokenDescription = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                new Claim("Id", user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FirstName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            }),
                Audience = configuration["JWT:Audience"],
                Issuer = configuration["JWT:Issuer"],
                Expires = DateTime.UtcNow.AddMinutes(double.Parse(configuration["JWT:Expire"])),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(tokenKey),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescription));

        }
    }

}
