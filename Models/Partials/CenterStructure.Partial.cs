using ChildCreches.Models;

namespace ChildCreches.Models;

// This partial restores navigation properties that may not be scaffolded
// due to missing/enforced FK constraints in the database. Keeping them in
// a partial prevents loss on subsequent scaffolding runs.
public partial class CenterStructure
{
    public virtual LocationState? State { get; set; }

    public virtual LocationDistrict? District { get; set; }

    public virtual LocationBlock? Block { get; set; }

    public virtual LocationGp? Gp { get; set; }

    public virtual LocationVillage? Village { get; set; }
}

