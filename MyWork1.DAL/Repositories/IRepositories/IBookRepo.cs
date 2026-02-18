using MyWork1.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWork1.DAL.Repositories.IRepositories
{
    public interface IBookRepo
    {
        Task<List<Book>> GetAllAsync ();
        Task<Book> GetByIdAsync (int id);
        Task AddBookAsync (Book book);
        void UpdateBook(Book book);
        void DeleteBook (int id);
        Task SaveBookChangesAsync();
        
    }
}
