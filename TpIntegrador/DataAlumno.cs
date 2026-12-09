using Clases;
using MySql.Data.MySqlClient;

namespace Clases
{
    public class DataAlumno
    {
        string connectionString;

        public DataAlumno(string server, string dataBase)
        {
            connectionString = $"Server={server}; Database={dataBase}; User ID=root; Password=;";
        }

        public MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(connectionString);
        }

        public List<Alumno> SeleccionarAlumnos()
        {
            List<Alumno> listaAlumnos = new List<Alumno>();

            try
            {
                using (MySqlConnection conexion = ObtenerConexion())
                {
                    conexion.Open();
                    string query = "SELECT * FROM Alumnos";
                    using (MySqlCommand comando = new MySqlCommand(query, conexion))
                    {
                        using (MySqlDataReader dr = comando.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                int legajo = dr.GetInt32("legajo");
                                string nombre = dr.GetString("nombre");
                                string apellido = dr.GetString("apellido");
                                float nota = dr.GetFloat("nota");

                                Alumno miAlumno = new Alumno(legajo, nombre, apellido, nota);
                                listaAlumnos.Add(miAlumno);
                            }

                        }

                    }

                }

                
            }
            catch (MySqlException ex)
            {
                throw ex;

            }

            return listaAlumnos;
        }

        public int InsertarAlumno(Alumno unAlumno)
        {
            int legajo = 0;

            try
            {
                MySqlConnection conexion = ObtenerConexion();
                conexion.Open();

                string query = "INSERT INTO alumnos(nombre, apellido, nota) VALUES(@nombre, @apellido, @nota)";
                MySqlCommand comando = new MySqlCommand(query, conexion);

                comando.Parameters.AddWithValue("@nombre", unAlumno.Nombre);
                comando.Parameters.AddWithValue("@apellido", unAlumno.Apellido);
                comando.Parameters.AddWithValue("@nota", unAlumno.Nota);

                comando.ExecuteNonQuery();

                MySqlCommand comando2 = new MySqlCommand("SELECT LAST_INSERT_ID();", conexion);
                legajo = Convert.ToInt32(comando2.ExecuteScalar());

                conexion.Close();
            }
            catch (MySqlException ex)
            {
                throw ex;
            }

            return legajo;
        }

        public int EliminarAlumno(int legajo)
        {
            int cantidad = 0;
            try
            {
                MySqlConnection conexion;

                conexion = ObtenerConexion();
                conexion.Open();

                string query = "DELETE FROM alumnos WHERE legajo = @legajo";
                MySqlCommand comando = new MySqlCommand(query, conexion);

                comando.Parameters.AddWithValue("@legajo", legajo);

                cantidad = comando.ExecuteNonQuery();

                conexion.Close();
            }
            catch (MySqlException ex)
            {
                throw ex;
            }

            return cantidad;
        }

        public int ModificarAlumno(Alumno unAlumno)
        {
            int cantidad = 0;
            try
            {
                MySqlConnection conexion;

                conexion = ObtenerConexion();
                conexion.Open();

                string query = "UPDATE Alumnos SET nombre = @nombre, apellido = @apellido, nota = @nota WHERE legajo = @legajo";
                MySqlCommand comando = new MySqlCommand(query, conexion);

                comando.Parameters.AddWithValue("@nombre", unAlumno.Nombre);
                comando.Parameters.AddWithValue("@apellido", unAlumno.Apellido);
                comando.Parameters.AddWithValue("@nota", unAlumno.Nota);
                comando.Parameters.AddWithValue("@legajo", unAlumno.Legajo);

                cantidad = comando.ExecuteNonQuery();

                conexion.Close();
            }
            catch (MySqlException ex)
            {
                throw ex;
            }

            return cantidad;
        }
    }
}
