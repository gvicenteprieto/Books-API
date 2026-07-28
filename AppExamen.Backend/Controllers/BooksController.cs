using AppExamen.Abstractions.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Threading.Tasks;

namespace AppExamen.Backend.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class BooksController(
        IBookRepository _repository,
        IBookService _service) : ControllerBase
    {

        [HttpGet("GetAllBooks")]
        public async Task<IActionResult> GetAllBooks()
        {
            var books = await _repository.GetAllBooksAsync();
            if (books.Count > 0)
                return Ok(books);
            else
                return NotFound(new { message = "No hay libros disponibles" });
        }

        [HttpGet("SearchBookByTitle")]
        public async Task<IActionResult> SearchBookByTitle([FromQuery] string criteria)
        {
            if (string.IsNullOrEmpty(criteria))
                return BadRequest(new { message = "El criterio de búsqueda no puede estar vacío" });

            var books = await _repository.SearchBookByTitleAsync(criteria);
            if (books.Count > 0)
                return Ok(books);
            else
                return NotFound(new { message = $"No se encontraron libros con '{criteria}'" });
        }

        [HttpGet("NonDeletedBooks")]
        public async Task<IActionResult> GetNonDeletedBooks()
        {
            var books = await _repository.GetNonDeletedBooksAsync();
            if (books.Count > 0)
                return Ok(books);
            else
                return BadRequest(new { message = "No hay libros no eliminados" });
        }

        [HttpPost("Consume")]
        public async Task<IActionResult> Consume()
        {
            var books = await _service.FetchBooksAsync();
            if (books.Count == 0)
                return StatusCode(500, new { message = "No se pudieron obtener datos externos" });

            int inserted = await _repository.AddOrUpdateAsync(books);
            return StatusCode(201, new
            {
                inserted = inserted,
                message = $"{inserted} libros insertados/actualizados"
            });
        }
    }
}