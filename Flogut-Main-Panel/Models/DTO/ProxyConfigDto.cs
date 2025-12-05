namespace Flogut_Main_Panel.Dtos;

public class ProxyConfigDto
{
    public string Domain      { get; set; }
    public string BackendUrl  { get; set; }
    public string DefenseType { get; set; } = "none";
    public int    CacheTTL    { get; set; } = 0;
    public int    RateLimit   { get; set; } = 0;
    public int    RateLimitBan{ get; set; } = 0;
}