using VehicleCollector.ViewModels;

namespace VehicleCollector
{
    public partial class MainPage : ContentPage
    {
        ViewModels.MainViewModel vm = new();

        public MainPage()
        {
            InitializeComponent();
            BindingContext = vm;
        }

        private async void OnFetchCarsClicked(object sender, EventArgs e)
        {
            await vm.LoadCarsAsync();
        }
    }
}