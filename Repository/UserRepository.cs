using System.Security.Cryptography.X509Certificates;
using Microsoft.Data.Sqlite;
using Models;
public class UserRepository : IUserRepository
{
    private string cadenaDeConexion = "Data Source = DB/Tienda_final.db";

    public Usuario GetUser(string username, string password)
    {
        const string query = "SELECT * FROM Usuarios WHERE User = @username AND Pass = @password";
        
        using (var connection = new SqliteConnection(cadenaDeConexion))
        {
            connection.Open();

            var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@username", username);
            command.Parameters.AddWithValue("@password", password);

            using (var reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    Usuario usuario = new Usuario();
                    usuario.Id = Convert.ToInt32(reader["Id"]);
                    usuario.Nombre = Convert.ToString(reader["Nombre"]);
                    usuario.User = Convert.ToString(reader["User"]);
                    usuario.Pass = Convert.ToString(reader["Pass"]);
                    usuario.Rol = Convert.ToString(reader["Rol"]);

                    return usuario;
                }
            }
            connection.Close();
        }
        return null;
    }
}