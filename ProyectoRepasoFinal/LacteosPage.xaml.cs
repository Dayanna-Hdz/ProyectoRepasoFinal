namespace ProyectoRepasoFinal;

public partial class LacteosPage : ContentPage
{
    BaseDatos bd = new BaseDatos();

    public LacteosPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        listaProductos.ItemsSource = await bd.ObtenerPorCategoria("Lacteos");
    }

    private async void BtnBorrarTabla_Clicked(object sender, EventArgs e)
    {
        bool confirmar = await DisplayAlert("Confirmar", "¿Seguro que deseas borrar la tabla de Lacteos?", "Sí", "No");
        if (confirmar)
        {
            await bd.EliminarTabla("Lacteos");
            listaProductos.ItemsSource = await bd.ObtenerPorCategoria("Lacteos");
        }
    }
}