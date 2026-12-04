namespace HW_3.Models;

public class Message
{
    public int Id { get; set; }
    public string? From { get; set; }
    public string? Text { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public string? To { get; set; }
    public bool Delivered { get; set; }
}
