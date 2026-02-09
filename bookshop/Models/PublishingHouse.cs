using System;
using System.Collections.Generic;

namespace bookshop.Models;

public partial class PublishingHouse
{
    public int Id { get; set; }

    public string NameHouse { get; set; } = null!;

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
