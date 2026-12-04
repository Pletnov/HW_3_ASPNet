namespace HW_3.Models.Filters
{
    public class MessageFilter
    {
        public string? From { get; set; }
        public string? Text { get; set; }
        public DateTime? Date { get; set; }
        public string? To { get; set; }
        public bool? Delivered { get; set; }
    }
}
