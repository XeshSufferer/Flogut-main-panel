using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Flogut_Main_Panel.Models;

public class Proxy
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; set; }
    public string Ip { get; set; } = "";
    public ProxyConfig Config { get; set; } = new ProxyConfig();
    public string Region { get; set; } = "Russia";
    public bool IsAlive { get; set; } = false;
}