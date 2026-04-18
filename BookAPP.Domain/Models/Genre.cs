using BookAPP.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookAPP.Domain.Models;

public class Genre : BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public ICollection<Book> Books { get; set; } = new List<Book>();
}