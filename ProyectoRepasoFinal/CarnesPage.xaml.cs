namespace ProyectoRepasoFinal;

public partial class CarnesPage : ContentPage
{
    BaseDatos bd = new BaseDatos();

    public CarnesPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        listaProductos.ItemsSource = await bd.ObtenerPorCategoria("Carnes");
    }

    private async void BtnBorrarTabla_Clicked(object sender, EventArgs e)
    {
        bool confirmar = await DisplayAlert("Confirmar", "¿Seguro que deseas borrar la tabla de Carnes?", "Sí", "No");
        if (confirmar)
        {
            await bd.EliminarTabla("Carnes");
            listaProductos.ItemsSource = await bd.ObtenerPorCategoria("Carnes");
        }
    }
}