using System;
using System.Collections.Generic;

namespace bookshop.Models;

public partial class BookLoan
{
    public int Id { get; set; }

    public int IdUser { get; set; }

    public DateOnly DateOfIssue { get; set; }

    public DateOnly PlannedReturnDate { get; set; }

    public DateOnly? ActualReturnDate { get; set; }

    public short IdStatus { get; set; }

    public int IdIsbn { get; set; }

    public virtual Book Book { get; set; } = null!;

    public virtual Status Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
