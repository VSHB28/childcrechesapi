using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChildCreches.Models;

// CenterStructure additions expected by services
public partial class CenterStructure
{
    [NotMapped]
    public bool IsActive { get; set; }

    [NotMapped]
    public bool IsDeleted { get; set; }
}

// Label master collection expected by services/mapping
public partial class TbllabelMaster
{
    [NotMapped]
    public ICollection<Tbllabel> Tbllabels { get; set; } = new List<Tbllabel>();
}

// Label navigation and FK expected by services
public partial class Tbllabel
{
    [NotMapped]
    public int LabelMasterId { get; set; }

    [NotMapped]
    public TbllabelMaster? LabelMaster { get; set; }
}

// Users geography user navigation expected by services/mapping
public partial class TblUsersGeography
{
    [NotMapped]
    public TblUser? User { get; set; }
}


