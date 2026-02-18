using MyWork1.DAL.Enum;
using MyWork1.Shared.Dtos.UserDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWork1.BLL.Services.IServices
{
    public interface IUserService
    {
        Task<GetUserDto> RegisterAsync(RegisterDto userDto);
        Task<ResultLoginDto> LoginAsync(LoginDto dto);
        Task AssginUserRoleAsync(int userId, Role role);
    }

}
