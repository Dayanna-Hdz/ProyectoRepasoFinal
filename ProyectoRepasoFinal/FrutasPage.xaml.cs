namespace ProyectoRepasoFinal;

public partial class FrutasPage : ContentPage
{
    BaseDatos bd = new BaseDatos();

    public FrutasPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        listaProductos.ItemsSource = await bd.ObtenerPorCategoria("Frutas y Verduras");
    }

    private async void BtnBorrarTabla_Clicked(object sender, EventArgs e)
    {
        bool confirmar = await DisplayAlert("Confirmar", "¿Seguro que deseas borrar la tabla de Frutas y Verduras?", "Sí", "No");
        if (confirmar)
        {
            await bd.EliminarTabla("Frutas y Verduras");
            listaProductos.ItemsSource = await bd.ObtenerPorCategoria("Frutas y Verduras");
        }
    }
}