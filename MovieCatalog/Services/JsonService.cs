using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using MovieCatalog.Models;

namespace MovieCatalog.Services
{
    public static class JsonService
    {
        private static string filePath = "movies.json";

        public static void Save(List<Movie> movies)
        {
            string json = JsonSerializer.Serialize(movies,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(filePath, json);
        }

        public static List<Movie> Load()
        {
            if (!File.Exists(filePath))
                return new List<Movie>();

            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Movie>>(json);
        }
    }
}
