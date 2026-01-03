using System;
using Microsoft.Data.SqlClient;

class Program
{
    static string connectionString =
      "Server=SUN02\\MAIN;Database=Visual;Trusted_Connection=True;TrustServerCertificate=True;";
    static void Main()
    {
       // InsertStudent("John Doe", "A diligent student", 20);
        DeleteStudent(1);
    }
    static void InsertStudent(string name,string description,int age)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string sql = "INSERT INTO Students (Name, Age,Description) VALUES (@name, @age,@description)";
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@age", age);
                command.Parameters.AddWithValue("@description", description);
                command.ExecuteNonQuery();
            }
        }
    }

    static void DeleteStudent(int id)
    {
        string sql = "DELETE FROM Students WHERE Id2=@id";

        using SqlConnection conn = new SqlConnection(connectionString);
        using SqlCommand cmd = new SqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", id);

        conn.Open();
        cmd.ExecuteNonQuery();
    }
}

