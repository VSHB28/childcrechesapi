using Newtonsoft.Json.Linq;

namespace ChildCreches.DTOs;

public class UserMasterCacheJsonDto
{
    public JObject? CachedJson { get; set; }
}