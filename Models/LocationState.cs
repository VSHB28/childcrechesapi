using System;
using System.Collections.Generic;

namespace ChildCreches.Models;

public partial class LocationState
{
    public int StateId { get; set; }

    public string? StateName { get; set; }

    public string? StateCode { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<CenterStructure> CenterStructures { get; set; } = new List<CenterStructure>();

    public virtual ICollection<ChildRegistrationAdmission> ChildRegistrationAdmissionBirthStates { get; set; } = new List<ChildRegistrationAdmission>();

    public virtual ICollection<ChildRegistrationAdmission> ChildRegistrationAdmissionNativeStates { get; set; } = new List<ChildRegistrationAdmission>();

    public virtual ICollection<DistrcitNative> DistrcitNatives { get; set; } = new List<DistrcitNative>();

    public virtual ICollection<LocationDistrict> LocationDistricts { get; set; } = new List<LocationDistrict>();

    public virtual ICollection<LocationDistrictsMl> LocationDistrictsMls { get; set; } = new List<LocationDistrictsMl>();

    public virtual ICollection<LocationStatesMl> LocationStatesMls { get; set; } = new List<LocationStatesMl>();

    public virtual ICollection<StateNative> StateNatives { get; set; } = new List<StateNative>();

    public virtual ICollection<TblUsersGeography> TblUsersGeographies { get; set; } = new List<TblUsersGeography>();
}
