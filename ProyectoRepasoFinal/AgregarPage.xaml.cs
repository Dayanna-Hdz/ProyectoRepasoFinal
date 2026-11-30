namespace ProyectoRepasoFinal;

public partial class AgregarPage : ContentPage
{
    BaseDatos bd = new BaseDatos();

    public AgregarPage()
    {
        InitializeComponent();
    }

    private async void BtnSubmit_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
            pickerCategoria.SelectedItem == null ||
            string.IsNullOrWhiteSpace(txtCantidad.Text))
        {
            await DisplayAlert("Aviso", "Por favor llena todos los campos", "OK");
            return;
        }

        Producto nuevo = new Producto();
        nuevo.Nombre = txtNombre.Text;
        nuevo.Categoria = pickerCategoria.SelectedItem.ToString()!;
        nuevo.Cantidad = txtCantidad.Text;

        await bd.Agregar(nuevo);
        await DisplayAlert("Listo", "Artículo agregado a " + nuevo.Categoria, "OK");

        txtNombre.Text = "";
        pickerCategoria.SelectedItem = null;
        txtCantidad.Text = "";
    }
}