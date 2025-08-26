namespace AdvertisingPlatforms.Services
{
    public interface IAdvertisingService
    {
        Task LoadFromFileAsync(IFormFile file);
        List<string> FindPlatformsForLocation(string location);
    }
}
