using System;
using System.Collections.Generic;

namespace Trenirovky;

public partial class Trenirovky
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public DateOnly? DataTime { get; set; }

    public string? Duration { get; set; }

    public string? Type { get; set; }

    public int? ProgressId { get; set; }

    public virtual Progress? Progress { get; set; }

    public virtual ICollection<Sportman> Sportmen { get; set; } = new List<Sportman>();
}
