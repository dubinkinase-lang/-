using System;
using System.Collections.Generic;

namespace WpfApp1;

public partial class User
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public string Passw { get; set; } = null!;

    public string Fio { get; set; } = null!;

    public string? Phone { get; set; }

    public string Role { get; set; } = null!;

    public DateTime RegDate { get; set; }

    public virtual ICollection<Group> Groups { get; set; } = new List<Group>();

    public virtual ICollection<Progress> Progresses { get; set; } = new List<Progress>();

    public virtual ICollection<Trenirovki> Trenirovkis { get; set; } = new List<Trenirovki>();

    public virtual ICollection<UserGroup> UserGroups { get; set; }
}
