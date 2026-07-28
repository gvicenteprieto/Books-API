using AppExamen.Abstractions.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppExamen.Abstractions.Interfaces
{
    public interface IBookService
    {
        Task<List<BookDTO>> FetchBooksAsync();
    }
}