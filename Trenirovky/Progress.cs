using System;
using System.Collections.Generic;

namespace Trenirovky;

public partial class Progress
{
    public int Id { get; set; }

    public string? Comments { get; set; }

    public int? Score { get; set; }

    public virtual ICollection<Trenirovky> Trenirovkies { get; set; } = new List<Trenirovky>();
}
