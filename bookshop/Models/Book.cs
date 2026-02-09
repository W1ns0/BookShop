using System;
using System.Collections.Generic;

namespace bookshop.Models;

public partial class Book
{
    public int Id { get; set; }

    public string Isbn { get; set; } = null!;

    public string NameBook { get; set; } = null!;

    public int IdAuthor { get; set; }

    public int IdGenre { get; set; }

    public int IdPublishingHouse { get; set; }

    public string YearPublish { get; set; } = null!;

    public int Page { get; set; }

    public int TotalCopies { get; set; }

    public int Available { get; set; }

    public string Description { get; set; } = null!;

    public string? PhotoUrl { get; set; }

    public virtual ICollection<BookLoan> BookLoans { get; set; } = new List<BookLoan>();

    public virtual Author Author { get; set; } = null!;

    public virtual Genre Genre { get; set; } = null!;

    public virtual PublishingHouse PublishingHouse { get; set; } = null!;
}
