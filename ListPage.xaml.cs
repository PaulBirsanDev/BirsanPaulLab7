namespace BirsanPaulLab7;
using BirsanPaulLab7.Models;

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
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnDeleteItemButtonClicked(object sender, EventArgs e)
    {
        // 1. Verificam daca este selectat un produs in lista
        if (listView.SelectedItem != null)
        {
            // 2. Obtinem produsul selectat si lista curenta
            var selectedProduct = listView.SelectedItem as Product;
            var shopList = (ShopList)BindingContext;

            // 3. Apelam metoda din baza de date pentru a sterge legatura
            await App.Database.DeleteListProductAsync(shopList.ID, selectedProduct.ID);

            // 4. Actualizam lista din interfata pentru a vedea modificarea
            listView.ItemsSource = await App.Database.GetListProductsAsync(shopList.ID);

            // Optional: Deselectam item-ul
            listView.SelectedItem = null;
        }
        else
        {
            await DisplayAlert("Eroare", "Te rog selecteaza un produs pentru a-l sterge.", "OK");
        }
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
        var shopl = (ShopList)BindingContext;

        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }

}