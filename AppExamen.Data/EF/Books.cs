using System;
using System.Collections.Generic;

namespace AppExamen.Data.EF;
public partial class Books
{
    public string Id { get; set; } = null!;
    public string Title { get; set; } = null!;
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