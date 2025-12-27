using System;
using System.Collections.Generic;

namespace WpfApp1;

public partial class Trenirovki
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Opis { get; set; }

    public string? Exercises { get; set; }

    public int? Duration { get; set; }

    public string? Diff { get; set; }

    public int TrenerId { get; set; }

    public DateTime CrDate { get; set; }

    public virtual ICollection<Progress> Progresses { get; set; } = new List<Progress>();

    public virtual User Trener { get; set; } = null!;
}
