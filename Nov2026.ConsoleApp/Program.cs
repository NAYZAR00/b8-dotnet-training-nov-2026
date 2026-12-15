using Microsoft.Data.SqlClient;
using System.Data;

Console.WriteLine("Hello, World!");

SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
sqlConnectionStringBuilder.DataSource = "localhost"; // server name or IP address
sqlConnectionStringBuilder.InitialCatalog = "Nov2026Db"; // database name
sqlConnectionStringBuilder.UserID = "sa"; // username
sqlConnectionStringBuilder.Password = "sasa@123"; // password
sqlConnectionStringBuilder.TrustServerCertificate = true;

SqlConnection connection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
//read
// try
// {
   
//     connection.Open();
    

//     SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.TblStudent", connection);
//     SqlDataAdapter adapter = new SqlDataAdapter(cmd);
//     DataTable db = new DataTable();

//     adapter.Fill(db);

//     Console.WriteLine($"Query successful. Rows returned: {db.Rows.Count}");
   


// }
// catch (SqlException ex)
// {
//     Console.WriteLine("Database connection or query failed:");
//     Console.WriteLine(ex.Message);
// }
// finally
// {
//     connection.Close();
// }
//end read
//create
// string query = @"INSERT INTO dbo.TblStudent (FirstName, LastName, Age, Major)
// VALUES
//     ('Grace', 'Park', 20, N'Physics')";
// try
// {
//     connection.Open();
//     SqlCommand command = new SqlCommand(query, connection);
//     int result = command.ExecuteNonQuery(); 

//     string message = result > 0 ? "Query executed successfully." : "No rows affected.";
//     Console.WriteLine(message);
// }
// catch (SqlException ex)
// {
//     Console.WriteLine("Database connection or query failed:");
//     Console.WriteLine(ex.Message);
// }
// finally
// {
//     connection.Close();
// }
//end create

// DELETE student
string deleteQuery = @"DELETE FROM dbo.TblStudent
                       WHERE FirstName = 'Ava'
                       AND LastName = 'Chen'";

try
{
    connection.Open();

    SqlCommand command = new SqlCommand(deleteQuery, connection);

    int result = command.ExecuteNonQuery();

    string message = result > 0
        ? "Student deleted successfully."
        : "No student found.";

    Console.WriteLine(message);
}
catch (SqlException ex)
{
    Console.WriteLine("Database connection or query failed:");
    Console.WriteLine(ex.Message);
}
finally
{
    connection.Close();
}


// UPDATE student
// string updateQuery = @"UPDATE dbo.TblStudent
//                        SET Age = 21
//                        WHERE FirstName = 'Ava'
//                        AND LastName = 'Chen'";

// try
// {
//     connection.Open();

//     SqlCommand command = new SqlCommand(updateQuery, connection);

//     int result = command.ExecuteNonQuery();

//     string message = result > 0
//         ? "Student updated successfully."
//         : "No student found.";

//     Console.WriteLine(message);
// }
// catch (SqlException ex)
// {
//     Console.WriteLine("Database connection or query failed:");
//     Console.WriteLine(ex.Message);
// }
// finally
// {
//     connection.Close();
// }

Console.Write("Press any key to exit...");
Console.ReadKey();
