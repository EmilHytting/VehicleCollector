using System.Net.Http.Json;
using System.Text.Json;
using VehicleCollector.Models;

namespace VehicleCollector.Services
{
    public class CarService
    {
        private readonly HttpClient _httpClient = new();

        public CarService()
        {
            _httpClient.BaseAddress = new Uri("http://ltpe4.web.techcollege.dk/");
        }

        public async Task<List<CarBase>> GetCarsAsync()
        {
            var response = await _httpClient.GetAsync("api/CarFamily");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            // Custom parsing to handle both car and carModel types
            var rawList = JsonSerializer.Deserialize<List<JsonElement>>(json, options);
            var cars = new List<CarBase>();

            foreach (var item in rawList)
            {
                var type = item.GetProperty("$type").GetString();
                if (type == "carModel")
                {
                    var carModel = new CarBase
                    {
                        Type = type,
                        CarId = item.GetProperty("carId").GetInt32(),
                        CarName = item.GetProperty("carName").GetString(),
                        CarYear = item.GetProperty("carYear").GetInt32(),
                        CarPrice = item.GetProperty("carPrice").GetInt32(),
                        CarModelName = item.GetProperty("carModel").GetString()
                    };
                    cars.Add(carModel);
                }
                else
                {
                    var car = new CarBase
                    {
                        Type = type,
                        CarId = item.GetProperty("carId").GetInt32(),
                        CarName = item.GetProperty("carName").GetString(),
                        CarYear = item.GetProperty("carYear").GetInt32(),
                        CarPrice = item.GetProperty("carPrice").GetInt32()
                    };
                    cars.Add(car);
                }
            }
            return cars;
        }
    }
}