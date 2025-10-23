using System;
using System.Collections.Generic;

namespace ChildCreches.Models.Scaffolded;

public partial class TblUsersGeography
{
    public int MappingId { get; set; }

    public int? UserId { get; set; }

    public int? StateId { get; set; }

    public int? DistrictId { get; set; }

    public int? BlockId { get; set; }

    public int GpId { get; set; }

    public int VillageId { get; set; }

    public int CenterId { get; set; }

    public bool? IsActive { get; set; }

    public DateOnly? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateOnly? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual LocationBlock? Block { get; set; }

    public virtual CenterStructure Center { get; set; } = null!;

    public virtual LocationDistrict? District { get; set; }

    public virtual LocationGp Gp { get; set; } = null!;

    public virtual LocationState? State { get; set; }

    public virtual TblUser? User { get; set; }

    public virtual LocationVillage Village { get; set; } = null!;
}
