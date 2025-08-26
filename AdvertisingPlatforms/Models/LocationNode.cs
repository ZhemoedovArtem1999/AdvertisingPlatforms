namespace AdvertisingPlatforms.Models
{
    public class LocationNode
    {
        public string Path { get; set; } = string.Empty;
        public List<string> PlatformNames { get; set; } = new List<string>();
        public Dictionary<string, LocationNode> Children { get; set;} = new Dictionary<string, LocationNode>();
    }
}
