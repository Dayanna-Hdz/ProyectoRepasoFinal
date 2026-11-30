namespace ProyectoRepasoFinal;

public partial class MenuPage : FlyoutPage
{
    BaseDatos bd = new BaseDatos();

    public MenuPage()
    {
        InitializeComponent();
    }

    private void IrAgregar_Clicked(object sender, EventArgs e)
    {
        Detail = new NavigationPage(new AgregarPage());
        IsPresented = false;
    }

    private void IrFrutas_Clicked(object sender, EventArgs e)
    {
        Detail = new NavigationPage(new FrutasPage());
        IsPresented = false;
    }

    private void IrLacteos_Clicked(object sender, EventArgs e)
    {
        Detail = new NavigationPage(new LacteosPage());
        IsPresented = false;
    }

    private void IrCarnes_Clicked(object sender, EventArgs e)
    {
        Detail = new NavigationPage(new CarnesPage());
        IsPresented = false;
    }

    private async void BtnBorrarInv_Clicked(object sender, EventArgs e)
    {
        bool confirmar = await DisplayAlert("Confirmar", "¿Deseas borrar TODO el inventario?", "Sí", "No");
        if (confirmar)
        {
            await bd.EliminarTodo();
            await DisplayAlert("Listo", "Todo el inventario fue eliminado", "OK");
            Detail = new NavigationPage(new AgregarPage());
            IsPresented = false;
        }
    }
}