using System;
using System.Collections.Generic;

namespace ChildCreches.Models.Scaffolded;

public partial class TblImmunizationList
{
    public int VaccinationId { get; set; }

    public string? VaccinationName { get; set; }

    public DateOnly? DueAge { get; set; }

    public DateOnly? SiteOfVaccination { get; set; }

    public string? Catageory { get; set; }

    public virtual ICollection<TblChildImmunization> TblChildImmunizations { get; set; } = new List<TblChildImmunization>();
}
