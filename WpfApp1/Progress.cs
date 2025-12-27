using System;
using System.Collections.Generic;

namespace WpfApp1;

public partial class Progress
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int TrenirovkiId { get; set; }

    public string Status { get; set; } = null!;

    public DateTime MarkDate { get; set; }

    public virtual Trenirovki Trenirovki { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
