using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

public partial class FlagValue
{
    [Key]
    public int Id { get; set; }

    public int ValueId { get; set; }

    [StringLength(500)]
    public string Value { get; set; } = null!;

    public int FlagId { get; set; }

    public int? Sequence { get; set; }

    public bool IsDeleted { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? CreatedAt { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? UpdatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public string? Icon { get; set; }

    public int? languageId { get; set; }

    [ForeignKey("FlagId")]
    [InverseProperty("FlagValues")]
    public virtual mstflag Flag { get; set; } = null!;
}
