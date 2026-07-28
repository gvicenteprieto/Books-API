using AppExamen.Abstractions.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppExamen.Abstractions.Interfaces
{
    public interface IBookRepository
    {
        Task<int> AddOrUpdateAsync(List<BookDTO> books);
        Task<List<BookDTO>> GetAllBooksAsync();
        Task<List<BookDTO>> SearchBookByTitleAsync(string criteria);
        Task<List<BookDTO>> GetNonDeletedBooksAsync();
    }
}