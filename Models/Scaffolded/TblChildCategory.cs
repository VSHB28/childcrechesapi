using System;
using System.Collections.Generic;

namespace ChildCreches.Models.Scaffolded;

public partial class TblChildCategory
{
    public int CategoriesId { get; set; }

    public int? Categories { get; set; }

    public DateOnly? Description { get; set; }

    public bool? AgeFrom { get; set; }

    public bool? AgeTo { get; set; }

    public virtual ICollection<TblChildTransfer> TblChildTransferCurrentCategoryNavigations { get; set; } = new List<TblChildTransfer>();

    public virtual ICollection<TblChildTransfer> TblChildTransferNewCategoryNavigations { get; set; } = new List<TblChildTransfer>();
}
