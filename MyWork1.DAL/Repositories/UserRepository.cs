using Microsoft.EntityFrameworkCore;
using MyWork1.DAL.Contexts;
using MyWork1.DAL.Entities;
using MyWork1.DAL.Repositories.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWork1.DAL.Repositories
{
    public class UserRepository(AppDbContext context) : IUserRepository
    {
        public async Task<User> CreateAsync(User user)
        {
            await context.AddAsync(user);
            await context.SaveChangesAsync();
            return user;
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await context.Users.ToListAsync();
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await context.Users.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task UpdateAsync(User user)
        {
            context.Users.Update(user);
            await context.SaveChangesAsync();
        }

    }

}
