using BookAPP.Domain.Enums;
using BookAPP.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookAPP.Domain.Models;

public class Book : BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Author { get; set; }
    public AuthorGender AuthorGender { get; set; }
    public decimal Price { get; set; }
    
    public Guid GenreId { get; set; }
    public Genre? Genre { get; set; }
}
