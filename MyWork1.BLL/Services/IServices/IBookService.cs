using MyWork1.Shared.Dtos.BookDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWork1.BLL.Services.IServices
{
    public interface IBookService
    {
        Task<List<ResultBookDto>> GetAllBooksAsync();
        Task<ResultBookDto> GetByIdBookAsync(int id);
        Task AddBookAsync(CreateBookDto dTo);
        void UpdateBook(UpdateBookDto dTo);
        void DeleteBookAsync(int id);
        Task SaveBookChangesAsync();

    }
}
