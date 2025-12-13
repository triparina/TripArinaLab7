namespace TripArinaLab7;
using TripArinaLab7.Models;

public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        Shop selectedShop = (ShopPicker.SelectedItem as Shop);
        slist.ShopID = selectedShop.ID;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }

    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)
       this.BindingContext)
        {
            BindingContext = new Product()
        });

    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var items = await App.Database.GetShopsAsync();
        ShopPicker.ItemsSource = (System.Collections.IList)items;
        ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");

        var shopl = (ShopList)BindingContext;

        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }

    async void OnDeleteItemClicked(object sender, EventArgs e)
    {
        var product = listView.SelectedItem as Product;

        if (product == null)
        {
            await DisplayAlert("Warning", "Please select an item to delete.", "OK");
            return;
        }

        var shopList = (ShopList)BindingContext;

        // Luăm ListProduct-ul care face legătura între listă și produs
        var listProducts = await App.Database.GetListProductsAsync(shopList.ID);

        var itemToDelete = listProducts.FirstOrDefault(p => p.ID == product.ID);

        if (itemToDelete != null)
        {
            // Ștergem înregistrarea din ListProduct (legătura)
            await App.Database.DeleteListProductAsync(
                new ListProduct
                {
                    ShopListID = shopList.ID,
                    ProductID = product.ID
                });

            // Reîncarcă lista după ștergere
            listView.ItemsSource = await App.Database.GetListProductsAsync(shopList.ID);
        }
    }

}