using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChildCreches.Models.Scaffolded;

public partial class tblChildCategory
{
    [Key]
    public int categoriesId { get; set; }

    public int? categories { get; set; }

    public DateOnly? description { get; set; }

    public bool? ageFrom { get; set; }

    public bool? ageTo { get; set; }

    [InverseProperty("currentCategoryNavigation")]
    public virtual ICollection<tblChildTransfer> tblChildTransfercurrentCategoryNavigations { get; set; } = new List<tblChildTransfer>();

    [InverseProperty("newCategoryNavigation")]
    public virtual ICollection<tblChildTransfer> tblChildTransfernewCategoryNavigations { get; set; } = new List<tblChildTransfer>();
}
