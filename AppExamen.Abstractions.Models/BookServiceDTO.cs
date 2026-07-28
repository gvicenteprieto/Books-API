using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AppExamen.Abstractions.Models
{
    public class BookServiceDTO
    {
        public string LibrosId { get; set; } = string.Empty; 
        public string Title { get; set; } = string.Empty;
        public string? Author { get; set; }
        public string? Catalog { get; set; }
        public string? Editorial { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public bool IsDeleted { get; set; }
    }
}
