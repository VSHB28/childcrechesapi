using System;
using System.Collections.Generic;

namespace ChildApp_BRD.Models;

public partial class CenterStructure
{
    public int CentreId { get; set; }

    public string? CentreCode { get; set; }

    public string? CentreName { get; set; }

    public int? PartnerId { get; set; }

    public int? CentreRegionId { get; set; }

    public int? CenterModelTypeId { get; set; }

    public int? StateId { get; set; }

    public int? DistrictId { get; set; }

    public int? BlockId { get; set; }

    public int? GpId { get; set; }

    public int? VillageId { get; set; }

    public int? CenterSetting { get; set; }

    public int? CenterSubSetting { get; set; }

    public int? CenterCapacity { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateOnly? LastUpdatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public string? CentreStatus { get; set; }

    public virtual LocationBlock? Block { get; set; }

    public virtual LocationDistrict? District { get; set; }

    public virtual LocationGp? Gp { get; set; }

    public virtual TblPatnerOrganitation? Partner { get; set; }

    public virtual LocationState? State { get; set; }

    public virtual ICollection<TblChildAttendanceDaily> TblChildAttendanceDailies { get; set; } = new List<TblChildAttendanceDaily>();

    public virtual ICollection<TblChildTransfer> TblChildTransferCurrentCenters { get; set; } = new List<TblChildTransfer>();

    public virtual ICollection<TblChildTransfer> TblChildTransferNewCenters { get; set; } = new List<TblChildTransfer>();

    public virtual ICollection<TblUsersGeography> TblUsersGeographies { get; set; } = new List<TblUsersGeography>();

    public virtual LocationVillage? Village { get; set; }
}
