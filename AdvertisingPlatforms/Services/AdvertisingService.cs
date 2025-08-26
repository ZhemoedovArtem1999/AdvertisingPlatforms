using AdvertisingPlatforms.Models;
using System.Data;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace AdvertisingPlatforms.Services
{
    public class AdvertisingService : IAdvertisingService
    {
        private readonly object _lockObject = new object();
        private LocationNode _root = new LocationNode { Path = "" };

        public async Task LoadFromFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Файл пустой");

            var newRoot = new LocationNode { Path = "" };

            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                string? line;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    try
                    {
                        var parts = line.Split(':', 2);
                        if (parts.Length != 2)
                            continue;

                        var platformName = parts[0].Trim();
                        var locationPaths = parts[1].Split(',')
                            .Select(x => x.Trim())
                            .Where(x => !string.IsNullOrEmpty(x))
                            .ToList();

                        if (locationPaths.Count == 0)
                            continue;

                        foreach (var location in locationPaths)
                        {
                            AddPlatformToLocationTree(newRoot, location, platformName);
                        }
                    }
                    catch
                    {
                        continue;
                    }
                }
            }

            lock (_lockObject)
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = JavaScriptEncoder.Create(UnicodeRanges.All), // Важно: включаем поддержку Unicode
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                string json = JsonSerializer.Serialize(newRoot, options);
                _root = newRoot;
            }
        }

        public List<string> FindPlatformsForLocation(string location)
        {
            if (string.IsNullOrEmpty(location) || !location.StartsWith('/'))
                return new List<string>();

            lock (_lockObject)
            {
                var result = new HashSet<string>();

                foreach (var platformName in _root.PlatformNames)
                {
                    result.Add(platformName);
                }

                if (location == "/")
                    return result.OrderBy(x => x).ToList();

                var parts = location.Split('/')
                    .Where(part => !string.IsNullOrEmpty(part))
                    .ToList();

                var currentNode = _root;

                foreach (var part in parts)
                {
                    if (currentNode.Children.TryGetValue(part, out var nextNode))
                    {
                        currentNode = nextNode;
                        foreach (var platformName in currentNode.PlatformNames)
                        {
                            result.Add(platformName);
                        }
                    }
                    else
                    {
                        break;
                    }
                }

                return result.OrderBy(x => x).ToList();
            }
        }


        private void AddPlatformToLocationTree(LocationNode root, string locationPath, string platformName)
        {
            if (locationPath == "/")
            {
                root.PlatformNames.Add(platformName);
                return;
            }

            var parts = locationPath.Split('/')
                .Where(part => !string.IsNullOrEmpty(part))
                .ToList();

            var currentNode = root;

            foreach (var part in parts)
            {
                if (!currentNode.Children.ContainsKey(part))
                {
                    currentNode.Children[part] = new LocationNode { Path = part };
                }

                currentNode = currentNode.Children[part];
            }

            currentNode.PlatformNames.Add(platformName);
        }
    }
}
