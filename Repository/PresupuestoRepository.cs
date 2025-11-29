using Models;
using Microsoft.Data.Sqlite;

public class PresupuestoRepository : IPresupuestoRepository
{
    private string cadenaDeConexion = "Data Source = DB/Tienda_final.db";

    public void CrearPresupuesto(Presupuesto _presupuesto)
    {
        using (var connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            string queryPresupuesto = "INSERT INTO Presupuestos (NombreDestinatario, FechaCreacion) VALUES (@nombre, @fecha)";
            var command = new SqliteCommand(queryPresupuesto, connection);
            command.Parameters.AddWithValue("@nombre", _presupuesto.NombreDestinatario);
            command.Parameters.AddWithValue("@fecha", _presupuesto.FechaCreacion.ToString("yyyy-MM-dd"));

            command.ExecuteNonQuery();

            connection.Close();
        }
    }

    public List<Presupuesto> ListarPresupuestos()
    {
        var listaPresupuestos = new List<Presupuesto>();
        string query = "SELECT * FROM Presupuestos";

        using (var connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            var command = new SqliteCommand(query, connection);

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    var presupuesto = new Presupuesto
                    {
                        IDPresupuesto = Convert.ToInt32(reader["idPresupuesto"]),
                        NombreDestinatario = Convert.ToString(reader["NombreDestinatario"]),
                        FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]),
                        Detalle = new List<PresupuestoDetalle>()
                    };

                    listaPresupuestos.Add(presupuesto);
                }
            }

            connection.Close();
        }
        return listaPresupuestos;
    }

    public Presupuesto ObtenerPresupuestoPorID(int id)
    {
        Presupuesto presupuesto = null;
        string query = "SELECT * FROM Presupuestos WHERE idPresupuesto = @id";

        using (var connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            using (var reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    presupuesto = new Presupuesto
                    {
                        IDPresupuesto = Convert.ToInt32(reader["idPresupuesto"]),
                        NombreDestinatario = Convert.ToString(reader["NombreDestinatario"]),
                        FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]),
                        Detalle = new List<PresupuestoDetalle>()
                    };

                    //para cargo los productos del presupuesto
                    presupuesto.Detalle = ObtenerDetallesPresupuesto(presupuesto.IDPresupuesto);
                }
            }
            connection.Close();
        }
        return presupuesto;
    }

    /*public List<PresupuestoDetalle> ObtenerDetallesPorID(int id)
    {
        List<PresupuestoDetalle> listaDetalles = new List<PresupuestoDetalle>();
        Producto productoAux = new Producto();
        string query = "SELECT * FROM PresupuestosDetalle WHERE idPresupuesto = @id";

        using (var connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    PresupuestoDetalle detalle = new PresupuestoDetalle
                    {
                        Producto = new Producto(),
                        Cantidad = Convert.ToInt32(reader["Cantidad"])
                    };
                    listaDetalles.Add(detalle);
                }
            }
            connection.Close();
        }

        return listaDetalles;
    }*/
    public List<PresupuestoDetalle> ObtenerDetallesPorID(int id)
    {
        List<PresupuestoDetalle> listaDetalles = new List<PresupuestoDetalle>();

        string query = @"
    SELECT pd.idProducto, pd.Cantidad, p.Descripcion, p.Precio 
    FROM PresupuestosDetalle    pd 
    INNER JOIN Productos p ON pd.idProducto = p.idProducto 
    WHERE pd.idPresupuesto = @id";

        using (var connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    PresupuestoDetalle detalle = new PresupuestoDetalle
                    {
                        Producto = new Producto
                        {
                            IDProducto = Convert.ToInt32(reader["idProducto"]),
                            Descripcion = Convert.ToString(reader["Descripcion"]),
                            Precio = Convert.ToInt32(reader["Precio"])
                        },
                        Cantidad = Convert.ToInt32(reader["Cantidad"])
                    };
                    listaDetalles.Add(detalle);
                }
            }
            connection.Close();
        }

        return listaDetalles;
    }

    public void ModificarPresupuesto(Presupuesto presupuesto)
    {
        string queryPresupuesto = "UPDATE Presupuestos SET NombreDestinatario = @nombre, FechaCreacion = @fecha WHERE idPresupuesto = @id";

        using (var connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            var command = new SqliteCommand(queryPresupuesto, connection);
            command.Parameters.AddWithValue("@nombre", presupuesto.NombreDestinatario);
            command.Parameters.AddWithValue("@fecha", presupuesto.FechaCreacion.ToString("yyyy-MM-dd"));
            command.Parameters.AddWithValue("@id", presupuesto.IDPresupuesto);
            command.ExecuteNonQuery();

            connection.Close();
        }
    }

    /*public void EliminarPresupuestoPorID(int id)
    {
        string queryEliminarPresupuesto = "DELETE FROM Presupuestos WHERE idPresupuesto = @id";

        using (var connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            var presupuestoCommand = new SqliteCommand(queryEliminarPresupuesto, connection);
            presupuestoCommand.Parameters.AddWithValue("@id", id);
            presupuestoCommand.ExecuteNonQuery();

            connection.Close();

        }
    }*/
    public void EliminarPresupuestoPorID(int id)
    {
        // Sentencias SQL necesarias:
        const string sqlDetalle = "DELETE FROM PresupuestosDetalle WHERE IDPresupuesto = @id";
        const string sqlPresupuesto = "DELETE FROM Presupuestos WHERE IDPresupuesto = @id";

        // Asumo que tienes tu cadena de conexión
        using var connection = new SqliteConnection(cadenaDeConexion);
        connection.Open();

        // 1. Eliminar los detalles (para satisfacer la restricción FOREIGN KEY)
        using (var commandDetalle = new SqliteCommand(sqlDetalle, connection))
        {
            commandDetalle.Parameters.AddWithValue("@id", id);
            commandDetalle.ExecuteNonQuery();
        }

        // 2. Eliminar el presupuesto principal
        using (var commandPresupuesto = new SqliteCommand(sqlPresupuesto, connection))
        {
            commandPresupuesto.Parameters.AddWithValue("@id", id);
            commandPresupuesto.ExecuteNonQuery();
        }
    }

    public void AgregarProductoAPresupuesto(int idPresupuesto, int idProducto, int cantidad)
    {
        using (var connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            string query = "INSERT INTO PresupuestosDetalle (idPresupuesto, idProducto, Cantidad) VALUES (@idPresupuesto, @idProducto, @cantidad)";

            var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@idPresupuesto", idPresupuesto);
            command.Parameters.AddWithValue("@idProducto", idProducto);
            command.Parameters.AddWithValue("@cantidad", cantidad);

            command.ExecuteNonQuery();
            connection.Close();
        }
    }

    private List<PresupuestoDetalle> ObtenerDetallesPresupuesto(int idPresupuesto)
    {
        var detalles = new List<PresupuestoDetalle>();

        string query = @"
    SELECT pd.idProducto, pd.Cantidad, p.Descripcion, p.Precio 
    FROM PresupuestosDetalle    pd 
    INNER JOIN Productos p ON pd.idProducto = p.idProducto 
    WHERE pd.idPresupuesto = @id";

        using (var connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();
            var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", idPresupuesto);

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    var detalle = new PresupuestoDetalle
                    {
                        Producto = new Producto
                        {
                            IDProducto = Convert.ToInt32(reader["idProducto"]),
                            Descripcion = Convert.ToString(reader["Descripcion"]),
                            Precio = Convert.ToInt32(reader["Precio"])
                        },
                        Cantidad = Convert.ToInt32(reader["Cantidad"])
                    };
                    detalles.Add(detalle);
                }
            }
            connection.Close();
        }
        return detalles;
    }
}