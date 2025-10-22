using System;
using System.Collections.Generic;

namespace ChildCreches.Models.Scaffolded;

public partial class TblChildImmunization
{
    public int Id { get; set; }

    public string? ChildId { get; set; }

    public int? VaccinationId { get; set; }

    public bool? VaccinationGiven { get; set; }

    public int? Source { get; set; }

    public DateOnly? VaccinationDate { get; set; }

    public int? Catageory { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateOnly? LastUpdatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public string? CentreStatus { get; set; }

    public virtual ChildRegistrationAdmission? Child { get; set; }

    public virtual TblImmunizationList? Vaccination { get; set; }
}
