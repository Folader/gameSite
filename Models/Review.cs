namespace GameWebServer.Models;

public class Review
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Text { get; set; } = "";
    public int Stars { get; set; }
}