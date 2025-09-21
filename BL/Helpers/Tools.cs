using BlImplementation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Helpers
{
    internal static class Tools
    {
        private static readonly HttpClient HttpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        // הקפד שאין רווח במפתח
        private static readonly string ApiKey = "686563717404c254452974cvocb694a";

        /// <summary>
        /// Validates an Israeli ID number using a checksum algorithm.
        /// </summary>
        internal static bool IsValidId(int id)
        {
            string idStr = id.ToString().PadLeft(9, '0');
            if (!Regex.IsMatch(idStr, @"^\d{9}$")) return false;

            int sum = 0;
            for (int i = 0; i < 9; i++)
            {
                int num = (idStr[i] - '0') * ((i % 2) + 1);
                sum += (num > 9) ? num - 9 : num;
            }
            return (sum % 10 == 0);
        }

        /// <summary>
        /// Checks if the given address is valid by basic format check.
        /// </summary>
        internal static bool IsValidAddress(string? address)
        {
            return !string.IsNullOrWhiteSpace(address) &&
                   Regex.IsMatch(address, @"^(?=.*\d)(?=.*[a-zA-Z\u0590-\u05FF]).{5,}$");
        }

        /// <summary>
        /// Retrieves coordinates (lat/lon) from an address using maps.co
        /// </summary>
        public static async Task<(double Latitude, double Longitude)> GetCoordinatesFromAddressAsync(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return (-1, -1);
            Console.WriteLine($"Using API Key: '{ApiKey}'");

            string url = $"https://geocode.maps.co/search?q={Uri.EscapeDataString(address)}&api_key={ApiKey}";

            Console.WriteLine($"API Key='{ApiKey}'");
            Console.WriteLine("Request URL: " + url);
            try
            {
                using var response = await HttpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
                Console.WriteLine("JSON Response:\n" + json); // לצורכי בדיקה

                var results = JsonSerializer.Deserialize<List<GeocodeResult>>(json);

                if (results == null || results.Count == 0)
                    return (-1, -1);

                if (!double.TryParse(results[0].lat, out double lat) ||
                    !double.TryParse(results[0].lon, out double lon))
                    return (-1, -1);

                return (lat, lon);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving coordinates: {ex.Message}");
                return (-1, -1);
            }
        }

        public static async Task<double> GetLatitudeAsync(string address)
        {
            var (lat, _) = await GetCoordinatesFromAddressAsync(address);
            return lat;
        }

        public static async Task<double> GetLongitudeAsync(string address)
        {
            var (_, lon) = await GetCoordinatesFromAddressAsync(address);
            return lon;
        }

        // סנכרוניות – לא מומלץ להשתמש אחרי שלב 7
        public static (double Latitude, double Longitude) GetCoordinatesFromAddress(string address) =>
            GetCoordinatesFromAddressAsync(address).Result;

        public static double GetLatitude(string address) =>
            GetLatitudeAsync(address).Result;

        public static double GetLongitude(string address) =>
            GetLongitudeAsync(address).Result;

        public static bool AreCoordinatesValid(double latitude, double longitude)
        {
            return latitude >= -90 && latitude <= 90 && longitude >= -180 && longitude <= 180;
        }

        /// <summary>
        /// Returns a string representation of an object's properties
        /// </summary>
        public static string ToStringProperty<T>(this T obj)
        {
            if (obj == null) return string.Empty;
            var properties = obj.GetType().GetProperties();
            return string.Join(", ", properties.Select(p => $"{p.Name}: {p.GetValue(obj)}"));
        }

        #region Distance calculation

        /// <summary>
        /// מחשב מרחק בין שתי נקודות גיאוגרפיות (Haversine formula).
        /// </summary>
        private static double GetDistance(double lat1, double lon1, double lat2, double lon2)
        {
            double earthRadiusKm = 6371;

            double dLat = DegreesToRadians(lat2 - lat1);
            double dLon = DegreesToRadians(lon2 - lon1);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return earthRadiusKm * c;
        }

        private static double DegreesToRadians(double degrees)
        {
            return degrees * Math.PI / 180;
        }

        #endregion

        /// <summary>
        /// תוצאה מה־API
        /// </summary>
        private class GeocodeResult
        {
            public string lat { get; set; }
            public string lon { get; set; }
        }


    }


}
