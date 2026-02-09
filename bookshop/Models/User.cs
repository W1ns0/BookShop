using System;
using System.Collections.Generic;

namespace bookshop.Models;

public partial class User
{
    public int Id { get; set; }

    public short IdRole { get; set; }

    public string Fullname { get; set; } = null!;

    public string ReaderTicket { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual ICollection<BookLoan> BookLoans { get; set; } = new List<BookLoan>();

    public virtual Role Role { get; set; } = null!;

    public string FullName => $"{FullName}";
}
