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
    public class BookRepo : IBookRepo
    {
        private readonly AppDbContext _appDbContext;
        private readonly DbSet<Book> _books;
        public BookRepo (AppDbContext context)
        {
            _appDbContext = context;
            _books = context.Books;
        }

        public async Task AddBookAsync(Book book)
        {
           await _books.AddAsync(book);
        }

        public void DeleteBook(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                _books.Remove(book);
            }
        }

        public async Task<List<Book>> GetAllAsync()
        {
            return await _books.ToListAsync();
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            return await _books.FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task SaveBookChangesAsync()
        {
            await _appDbContext.SaveChangesAsync();
        }

        public void UpdateBook(Book book)
        {
            _books.Update(book);
        }
    }
}
