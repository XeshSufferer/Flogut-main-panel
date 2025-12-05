using MongoDB.Bson.Serialization.Attributes;

namespace Flogut_Main_Panel.Models;

public class DomainConfig
{
    [BsonId]
    public string Domain      { get; set; } = null!;   // PK
    public string BackendUrl  { get; set; } = null!;
    public string DefenseType { get; set; } = "none";
    public int    CacheTTL    { get; set; }
    public int    RateLimit   { get; set; }
    public int    RateLimitBan{ get; set; }
}