using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppExamen.Abstractions.Models
{
    public class BookDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Author { get; set; }
        public string? Catalog { get; set; }        
        public string? Editorial { get; set; }    
        public string? CreatedBy { get; set; }     
        public DateTime CreatedOn { get; set; }     
        public bool IsDeleted { get; set; }      
        public DateTime LoadDate { get; set; }     
        public DateTime? UpdatedOn { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
