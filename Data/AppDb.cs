using Microsoft.Data.Sqlite;
using GameWebServer.Models;

namespace GameWebServer.Data;

public class AppDb
{
    private readonly string _db = "site.db";

    public AppDb()
    {
        using var con = new SqliteConnection($"Data Source={_db}");
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
        CREATE TABLE IF NOT EXISTS Reviews(
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT,
            Text TEXT,
            Stars INTEGER
        );";
        cmd.ExecuteNonQuery();
    }

    public List<Review> GetReviews()
    {
        var list = new List<Review>();

        using var con = new SqliteConnection($"Data Source={_db}");
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT Id,Name,Text,Stars FROM Reviews ORDER BY Id DESC";

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Review
            {
                Id = r.GetInt32(0),
                Name = r.GetString(1),
                Text = r.GetString(2),
                Stars = r.GetInt32(3)
            });
        }

        return list;
    }

    public void AddReview(Review review)
    {
        using var con = new SqliteConnection($"Data Source={_db}");
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = "INSERT INTO Reviews(Name,Text,Stars) VALUES($n,$t,$s)";

        cmd.Parameters.AddWithValue("$n", review.Name);
        cmd.Parameters.AddWithValue("$t", review.Text);
        cmd.Parameters.AddWithValue("$s", review.Stars);

        cmd.ExecuteNonQuery();
    }
}
