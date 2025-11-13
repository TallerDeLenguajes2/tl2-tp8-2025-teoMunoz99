using Microsoft.Data.Sqlite;
using Models;

public class ProductoRepository : IProductoRepository
{
    private string cadenaDeConexion = "Data Source = DB/Tienda_final.db";
    public void CrearProducto(Producto _producto)
    {
        string query = "INSERT INTO Productos (Descripcion, Precio) VALUES (@des,@pre)";


        using (var connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@des", _producto.Descripcion);
            command.Parameters.AddWithValue("pre", _producto.Precio);

            command.ExecuteNonQuery();

            connection.Close();
        }

    }

    public void ModificarProducto(int _id, string _nuevoNombre, int _nuevoPrecio)
    {
        string query = "UPDATE Productos SET Descripcion = @nuevaDes, Precio = @nuevoPrecio WHERE IDProducto = @id";

        using (var connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            var command = new SqliteCommand(query, connection);

            command.Parameters.AddWithValue("@nuevaDes", _nuevoNombre);
            command.Parameters.AddWithValue("@nuevoPrecio", _nuevoPrecio);
            command.Parameters.AddWithValue("@id", _id);

            command.ExecuteNonQuery();

            connection.Close();
        }
    }
    public List<Producto> ListarProductos()
    {
        List<Producto> listaProductos = new List<Producto>();
        string query = "SELECT * FROM Productos";

        using (var connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            var command = new SqliteCommand(query, connection);

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    var producto = new Producto
                    {
                        IDProducto = Convert.ToInt32(reader["idProducto"]),
                        Descripcion = Convert.ToString(reader["Descripcion"]),
                        Precio = Convert.ToInt32(reader["Precio"])
                    };

                    listaProductos.Add(producto);
                }
            }

            connection.Close();
        }
        return listaProductos;
    }

    public Producto ObtenerProductoPorID(int _id)
    {
        Producto producto = new Producto();
        string query = "SELECT * FROM Productos WHERE IDProducto = @id";

        using (var connection = new SqliteConnection(cadenaDeConexion))
        {

            connection.Open();

            var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", _id);

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    producto.IDProducto = Convert.ToInt32(reader["IDProducto"]);
                    producto.Descripcion = Convert.ToString(reader["Descripcion"]);
                    producto.Precio = Convert.ToInt32(reader["Precio"]);
                }
            }

            connection.Close();
        }
        return producto;
    }

    public void EliminarProductoPorID(int _id)
    {
        string query = "DELETE FROM Productos WHERE IDProducto = @id";

        using (var connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", _id);
            command.ExecuteNonQuery();

            connection.Close();
        }
    }
}