using SQLite;

namespace ProyectoRepasoFinal
{
    public class Producto
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Categoria { get; set; } = "";
        public string Cantidad { get; set; } = ""; // Se muestra en la columna "Peso" de la tabla
    }
}
