using Microsoft.Maui.Devices.Sensors;
using Plugin.LocalNotification;
using TripArinaLab7.Models;
namespace TripArinaLab7;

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

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;

        // 1. Apel către metoda de ștergere din baza de date
        await App.Database.DeleteShopAsync(shop);

        // 2. Navigare înapoi la pagina precedentă (lista de magazine)
        await Navigation.PopAsync();
    }

    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        // 1. Solicitare Permisiuni Notificare (Corect)
        if (await LocalNotificationCenter.Current.AreNotificationsEnabled() == false)
        {
            await LocalNotificationCenter.Current.RequestNotificationPermission();
        }

        var shop = (Shop)BindingContext;
        var address = shop.Adress;

        // 2. Preluare Locații
        var locations = await Geocoding.GetLocationsAsync(address);
        var shoplocation = locations?.FirstOrDefault(); // Poate fi NULL
        var myLocation = await Geolocation.GetLocationAsync(); // Poate fi NULL

        //  VERIFICARE CRITICĂ #1: Verifică dacă adresa magazinului este validă
        if (shoplocation == null)
        {
            // Dacă nu găsește adresa, aplicația nu poate continua
            await DisplayAlert("Eroare Adresă", "Adresa magazinului nu a putut fi găsită. Verifică adresa introdusă.", "OK");
            return; // Oprește execuția
        }

        //  VERIFICARE CRITICĂ #2: Verifică locația curentă
        if (myLocation == null)
        {
            // Dacă GPS-ul nu funcționează, nu putem calcula distanța.
            await DisplayAlert("Eroare Locație", "Locația ta curentă nu a putut fi preluată. Activează GPS-ul emulatorului/dispozitivului.", "OK");

            // În acest caz, nu putem calcula distanța, dar tot trebuie să deschidem harta la magazin.
            // Trecem la deschiderea hărții direct.
        }
        else
        {
            // 3. CALCUL DISTANȚĂ: Se execută DOAR dacă myLocation este valid
            var distance = myLocation.CalculateDistance(shoplocation, DistanceUnits.Kilometers);

            // 4. Trimitere Notificare
            if (distance < 5)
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
        }

        // 5. Deschide Harta (Se întâmplă întotdeauna dacă shoplocation NU e null)
        var options = new MapLaunchOptions
        {
            Name = "Magazinul meu preferat"
        };
        await Map.OpenAsync(shoplocation, options);
    }
}
        