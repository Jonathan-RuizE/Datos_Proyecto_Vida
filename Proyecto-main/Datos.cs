using System;
using System.Data.SqlClient;
public class Datos
{
    private string connectionString = "Server=TU_SERVIDOR;Database=ProyectoVida;Trusted_Connection=True;";
    public void GuardarInicioSesion(string username)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "INSERT INTO Logins (Username, LoginTime) VALUES (@Username, @LoginTime)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@LoginTime", DateTime.Now);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
    public void GuardarRegistro(string nombre, string apellidos, string tipoDocumento, string numeroDocumento, string correo, DateTime fechaNacimiento, string contraseña)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "INSERT INTO Logins (Nombre, Apellidos, TipoDocumento, NumeroDocumento, Correo, FechaNacimiento, Contraseña, LoginTime) VALUES (@Nombre, @Apellidos, @TipoDocumento, @NumeroDocumento, @Correo, @FechaNacimiento, @Contraseña, @LoginTime)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Nombre", nombre);
            cmd.Parameters.AddWithValue("@Apellidos", apellidos);
            cmd.Parameters.AddWithValue("@TipoDocumento", tipoDocumento);
            cmd.Parameters.AddWithValue("@NumeroDocumento", numeroDocumento);
            cmd.Parameters.AddWithValue("@Correo", correo);
            cmd.Parameters.AddWithValue("@FechaNacimiento", fechaNacimiento);
            cmd.Parameters.AddWithValue("@Contraseña", contraseña);
            cmd.Parameters.AddWithValue("@LoginTime", DateTime.Now);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}