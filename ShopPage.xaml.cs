using Android.Locations;
using BirsanPaulLab7;
using BirsanPaulLab7.Models;
namespace BirsanPaulLab7;

public partial class ShopPage : ContentPage
{

    public ShopPage()
    {
        InitializeComponent();

    }
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }

    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        var address = shop.Adress;
        var locations = await Geocoding.GetLocationsAsync(address);
        var location = locations?.FirstOrDefault();
        // var myLocation = await Geolocation.GetLocationAsync();
        var myLocation = new Location(46.7731796289, 23.6213886738);
        Map.OpenAsync(location, options);
        if (distance < 4)
        {
            var request = new NotificationRequest
            {
                Title = "Ai de facut cumparaturi in apropiere!",
                Description = address,
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = DateTime.Now.AddSeconds(1)
                }
            };
            LocalNotificationCenter.Current.Show(request);
        }
        await Map.OpenAsync(location, options);

        var distance = myLocation.CalculateDistance(location,
        DistanceUnits.Kilometers);
        var options = new MapLaunchOptions
        {
            Name = "Magazinul meu preferat" };
            
        }
    }
    
 



}
