using SQLite;

namespace ProyectoRepasoFinal
{
    public class BaseDatos
    {
        SQLiteAsyncConnection? db;

        async Task Conectar()
        {
            if (db != null) return;

            string ruta = Path.Combine(FileSystem.AppDataDirectory, "tienda.db3");
            db = new SQLiteAsyncConnection(ruta);
            await db.CreateTableAsync<Producto>();
        }

        public async Task Agregar(Producto p)
        {
            await Conectar();
            await db!.InsertAsync(p);
        }

        public async Task<List<Producto>> ObtenerPorCategoria(string categoria)
        {
            await Conectar();
            return await db!.Table<Producto>().Where(p => p.Categoria == categoria).ToListAsync();
        }

        public async Task EliminarTabla(string categoria)
        {
            await Conectar();
            await db!.ExecuteAsync("DELETE FROM Producto WHERE Categoria = ?", categoria);
        }

        public async Task EliminarTodo()
        {
            await Conectar();
            await db!.DeleteAllAsync<Producto>();
        }
    }
}