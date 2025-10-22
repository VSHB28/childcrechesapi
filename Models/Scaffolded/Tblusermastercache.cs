using System;
using System.Collections.Generic;

namespace ChildCreches.Models.Scaffolded;

public partial class Tblusermastercache
{
    public int Id { get; set; }

    public string CachedJson { get; set; } = null!;

    public decimal? CachedSizeMb { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public bool? IsRefreshing { get; set; }

    public bool? IsDeleted { get; set; }
}
