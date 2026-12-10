namespace NutritionCalculatorApp.Models
{
    // One chat message. SenderId and ReceiverId point to Users.Id
    public class ChatMessage
    {
        public int Id { get; set; }
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        public string MessageText { get; set; } = string.Empty;
        public DateTime SentAt { get; set; }

        // Filled in from the Users table so we can show the name
        public string SenderName { get; set; } = string.Empty;
    }
}
