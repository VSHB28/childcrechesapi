using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

[Table("locationStates_ML")]
[Index("StateId", Name = "IX_locationStates_ML_StateId")]
public partial class locationStates_ML
{
    [Key]
    public int StateTranslationId { get; set; }

    [StringLength(50)]
    public string? StateName { get; set; }

    public int? LanguageCode { get; set; }

    public int? StateId { get; set; }

    [ForeignKey("StateId")]
    [InverseProperty("locationStates_MLs")]
    public virtual locationState? State { get; set; }
}
