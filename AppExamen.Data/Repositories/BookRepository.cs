using AppExamen.Abstractions.Interfaces;
using AppExamen.Abstractions.Models;
using AppExamen.Data.EF;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AppExamen.Data.Repositories
{
    public class BookRepository(AppExamenDBContext _context) : IBookRepository
    {
        public async Task<int> AddOrUpdateAsync(List<BookDTO> books)
        {
            int inserted = 0;
            foreach (var dto in books)
            {
                var existing = await _context.Books
                    .FirstOrDefaultAsync(b => b.Id == dto.Id && b.IsDeleted == false);

                if (existing == null)
                {
                    var newBook = new Books
                    {
                        Id = dto.Id,
                        Title = dto.Title,
                        Author = dto.Author,
                        Catalog = dto.Catalog,
                        Editorial = dto.Editorial,
                        CreatedBy = dto.CreatedBy,
                        CreatedOn = dto.CreatedOn,
                        IsDeleted = dto.IsDeleted,
                        LoadDate = DateTime.Now,
                        UpdatedBy = "System"
                    };
                    _context.Books.Add(newBook);
                    inserted++;
                }
                else
                {
                    existing.Title = dto.Title ?? existing.Title;
                    existing.Author = dto.Author ?? existing.Author;
                    existing.Catalog = dto.Catalog ?? existing.Catalog;
                    existing.Editorial = dto.Editorial ?? existing.Editorial;
                    existing.CreatedBy = dto.CreatedBy ?? existing.CreatedBy;
                    existing.CreatedOn = dto.CreatedOn;
                    existing.IsDeleted = dto.IsDeleted;
                    existing.UpdatedOn = DateTime.Now;
                    existing.UpdatedBy = "System";
                }
            }
            await _context.SaveChangesAsync();
            return inserted;
        }

        public async Task<List<BookDTO>> GetAllBooksAsync()
        {
            return await _context.Books
                .Where(b => b.IsDeleted == false)
                .Select(b => new BookDTO
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Catalog = b.Catalog,
                    Editorial = b.Editorial,
                    CreatedBy = b.CreatedBy,
                    CreatedOn = b.CreatedOn,
                    IsDeleted = b.IsDeleted,
                    LoadDate = b.LoadDate,
                    UpdatedOn = b.UpdatedOn,
                    UpdatedBy = b.UpdatedBy
                })
                .ToListAsync();
        }

        public async Task<List<BookDTO>> SearchBookByTitleAsync(string criteria)
        {
            return await _context.Books
                .Where(b => b.IsDeleted == false && b.Title.Contains(criteria))
                .Select(b => new BookDTO
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Catalog = b.Catalog,
                    Editorial = b.Editorial,
                    CreatedBy = b.CreatedBy,
                    CreatedOn = b.CreatedOn,
                    IsDeleted = b.IsDeleted,
                    LoadDate = b.LoadDate,
                    UpdatedOn = b.UpdatedOn,
                    UpdatedBy = b.UpdatedBy
                })
                .ToListAsync();
        }

        public async Task<List<BookDTO>> GetNonDeletedBooksAsync()
        {
            return await _context.Books
                .Where(b => b.IsDeleted == false)
                .Select(b => new BookDTO
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Catalog = b.Catalog,
                    Editorial = b.Editorial,
                    CreatedBy = b.CreatedBy,
                    CreatedOn = b.CreatedOn,
                    IsDeleted = b.IsDeleted,
                    LoadDate = b.LoadDate,
                    UpdatedOn = b.UpdatedOn,
                    UpdatedBy = b.UpdatedBy
                })
                .ToListAsync();
        }
    }
}