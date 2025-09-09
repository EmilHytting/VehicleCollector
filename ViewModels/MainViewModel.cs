using VehicleCollector.Models;
using VehicleCollector.Services;
using System.Collections.ObjectModel;

namespace VehicleCollector.ViewModels
{
    public class MainViewModel
    {
        public ObservableCollection<CarBase> Cars { get; set; } = new();
        private readonly CarService _carService = new();

        public async Task LoadCarsAsync()
        {
            var cars = await _carService.GetCarsAsync();
            Cars.Clear();
            foreach (var car in cars)
                Cars.Add(car);
        }
    }
}