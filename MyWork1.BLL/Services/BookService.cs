using AutoMapper;
using MyWork1.BLL.Mapping;
using MyWork1.BLL.Services.IServices;
using MyWork1.DAL.Entities;
using MyWork1.DAL.Repositories.IRepositories;
using MyWork1.Shared.Dtos.BookDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWork1.BLL.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepo _bookRepo;
        private readonly IMapper _mapping;
        public BookService (IBookRepo bookRepo, IMapper mapping)
        {
            _bookRepo = bookRepo;
            _mapping = mapping;
        }

        public async Task AddBookAsync(CreateBookDto dTo)
        {
            var book = _mapping.Map<Book>(dTo);
            await _bookRepo.AddBookAsync(book);
        }

        public void DeleteBookAsync(int id)
        {
            _bookRepo.DeleteBook(id);
        }

        public async Task<List<ResultBookDto>> GetAllBooksAsync()
        {
            var book = await _bookRepo.GetAllAsync();
            return _mapping.Map<List<ResultBookDto>>(book);
        }

        public async Task<ResultBookDto> GetByIdBookAsync(int id)
        {
            var book = await _bookRepo.GetByIdAsync(id);
            return _mapping.Map<ResultBookDto>(book);
        }

        public async Task SaveBookChangesAsync()
        {
           await _bookRepo.SaveBookChangesAsync();
        }

        public void UpdateBook(UpdateBookDto dTo)
        {
          var book = _bookRepo.GetByIdAsync(dTo.Id).Result;
            if (book == null) return;
            _mapping.Map(dTo, book);
            _bookRepo.UpdateBook(book);
        }
    }
}
