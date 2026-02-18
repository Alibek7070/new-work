using AutoMapper;
using MyWork1.DAL.Entities;
using MyWork1.Shared.Dtos.BookDto;
using MyWork1.Shared.Dtos.UserDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWork1.BLL.Mapping
{
    public class AutoMapping : Profile
    {
       public AutoMapping() 
        {
           CreateMap<Book, ResultBookDto>();
            CreateMap<CreateBookDto, Book>();
            CreateMap<UpdateBookDto, Book>();

            CreateMap<User, GetUserDto>().ReverseMap();
            CreateMap<User, LoginDto>().ReverseMap();
            CreateMap<User, ResultLoginDto>().ReverseMap();
            CreateMap<User, RegisterDto>().ReverseMap();

        }
    }
}
