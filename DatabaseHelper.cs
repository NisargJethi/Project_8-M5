using System.Data.SqlClient;

public class DatabaseHelper
{
    public void GetUserData(string userId)
    {
        // SECURE: Using parameters instead of string concatenation
        string query = "SELECT * FROM Users WHERE UserId = @id";
        // SqlCommand cmd = new SqlCommand(query, connection);
        // cmd.Parameters.AddWithValue("@id", userId);
    }
}