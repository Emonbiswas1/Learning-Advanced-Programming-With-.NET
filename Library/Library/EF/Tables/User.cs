using System;
using System.Collections.Generic;

namespace Library.EF.Tables;

public partial class User
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int BookCount { get; set; }

    public string BorrowDate { get; set; } = null!;

    public string ReturnDate { get; set; } = null!;
}
