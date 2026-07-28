using AppExamen.Abstractions.Interfaces;
using AppExamen.Abstractions.Models;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace AppExamen.Infrastructure.Services
{
    public class BookService(HttpClient _client) : IBookService
    {
        public async Task<List<BookDTO>> FetchBooksAsync()
        {
            try
            {
                var response = await _client.GetAsync("backend/libros");
                response.EnsureSuccessStatusCode();

                var external = await response.Content.ReadFromJsonAsync<List<BookServiceDTO>>();
                if (external == null) return new List<BookDTO>();

                return external.Select(e => new BookDTO
                {
                    Id = e.LibrosId,
                    Title = e.Title,
                    Author = e.Author,
                    Catalog = e.Catalog,
                    Editorial = e.Editorial,
                    CreatedBy = e.CreatedBy,
                    CreatedOn = e.CreatedOn,
                    IsDeleted = e.IsDeleted
                }).ToList();
            }
            catch
            {
                return new List<BookDTO>();
            }
        }
    }
}