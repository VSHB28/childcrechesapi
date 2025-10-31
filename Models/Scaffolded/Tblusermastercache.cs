using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("tblusermastercache")]
public partial class tblusermastercache
{
    [Key]
    public int Id { get; set; }

    [Column(TypeName = "jsonb")]
    public string CachedJson { get; set; } = null!;

    public decimal? CachedSizeMb { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? CreatedOn { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? UpdatedOn { get; set; }

    public bool? IsRefreshing { get; set; }

    public bool? IsDeleted { get; set; }
}
