using System;
using System.Collections.Generic;

namespace Trenirovky;

public partial class Sportman
{
    public int Id { get; set; }

    public string? FristName { get; set; }

    public string? LastName { get; set; }

    public DateOnly? Birthday { get; set; }

    public string? Category { get; set; }

    public string? LevelofExp { get; set; }

    public int? TrenirovkaId { get; set; }

    public virtual Trenirovky? Trenirovka { get; set; }
}
