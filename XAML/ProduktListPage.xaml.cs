using System.Collections.ObjectModel;

namespace XAML;

public partial class ProduktListPage : ContentPage
{
	private ObservableCollection<Produkt> _produkty = new ObservableCollection<Produkt>
	{
        new Produkt("Procesor Intel i3 8100", 899, "Procesory", 4),
        new Produkt("Karta graficzna GTX 1660TI", 1649, "Karty graficzne", 0),
        new Produkt("Pamięć RAM 16 GB", 229, "Pamięci RAM", 12),
        new Produkt("Dysk SSD 512 GB", 349, "Dysk SSD", 7)
    };

	public ProduktListPage()
	{
		InitializeComponent();
        ProductCollectionView.ItemsSource = _produkty;
        RefreshCounter();
    }

    private void ProductSelected(object sender, SelectionChangedEventArgs e)
    {
        //if (e.CurrentSelection.FirstOrDefault() is Produkt selectedProduct)
        //{
        //    await DisplayAlertAsync("Wybrano",
        //                            $"Wybrano produkt: {selectedProduct.Nazwa}",
        //                            "OK");
        //}

        if (e.CurrentSelection.FirstOrDefault() is Produkt selectedProduct)
        {
            SelectProductLabel.Text = $"Wybrano produkt: {selectedProduct.Nazwa}";
        }
        else
        {
            SelectProductLabel.Text = "Wybrano produkt: Brak";
        }
    }

    private void RefreshCounter()
    {
        ProductCountLabel.Text = $"Produktów: {_produkty.Count}";
    }

    private void AddProdukt(object sender, EventArgs e)
    {
        int licznik = _produkty.Count + 1;
        _produkty.Add(new Produkt($"Nowy produk: {licznik}", 0, "Kategoria", 0));
        RefreshCounter();
    }

    private void DeleteProdukt(object sender, EventArgs e)
    {
        if (ProductCollectionView.SelectedItem is Produkt selectedProduct)
        {
            _produkty.Remove(selectedProduct);
            RefreshCounter();
        }
        else
        {
            DisplayAlert("Usun", "Najpierw wybierz produkt z listyy", "Ok");
        }
    }

    private void EditProduct(object sender, EventArgs e)
    {
        if (ProductCollectionView.SelectedItem is Produkt selectedProduct)
        {
            selectedProduct.Cena += 10;
        }
    }

    private async void NewProduct(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(NewProductPage));
    }
}