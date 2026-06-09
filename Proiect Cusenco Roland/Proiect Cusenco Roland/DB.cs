using System.Data.SqlClient;

namespace ProiectCusencoRoland
{
    public static class DB
    {
        // Modifica doar numele fisierului .mdf daca e diferit
        private static string conn =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\FitnessDB.mdf;Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            var c = new SqlConnection(conn);
            c.Open();
            return c;
        }
    }

    // Utilizatorul logat curent
    public static class Sesiune
    {
        public static int Id { get; set; }
        public static string Nume { get; set; }
        public static string Rol { get; set; }
    }
}
