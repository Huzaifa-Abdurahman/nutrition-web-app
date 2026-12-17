using Microsoft.Data.SqlClient;
using NutritionCalculatorApp.Models;

namespace NutritionCalculatorApp.Services
{
    public class MessageService
    {
        private readonly string _connectionString;
        private readonly UserService _userService;

        public MessageService(IConfiguration configuration, UserService userService)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found.");

            _userService = userService;
        }

        // Creates the Messages table.
        // Users must exist first, because Messages points to it.
        public async Task CreateTableAsync()
        {
            await _userService.CreateTableAsync();

            string query = @"
                IF OBJECT_ID('Messages', 'U') IS NULL
                BEGIN
                    CREATE TABLE Messages
                    (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        SenderId INT NOT NULL,
                        ReceiverId INT NOT NULL,
                        MessageText NVARCHAR(1000) NOT NULL,
                        SentAt DATETIME2 NOT NULL DEFAULT GETDATE(),
                        CONSTRAINT FK_Messages_Sender
                            FOREIGN KEY (SenderId) REFERENCES Users(Id),
                        CONSTRAINT FK_Messages_Receiver
                            FOREIGN KEY (ReceiverId) REFERENCES Users(Id)
                    );
                END;";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);
            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        // Saves one message
        public async Task<bool> SendAsync(int senderId, int receiverId, string text)
        {
            await CreateTableAsync();

            text = text.Trim();

            if (senderId <= 0 || receiverId <= 0 || senderId == receiverId ||
                string.IsNullOrWhiteSpace(text) || text.Length > 1000)
            {
                return false;
            }

            string query = @"
                INSERT INTO Messages (SenderId, ReceiverId, MessageText)
                SELECT @SenderId, @ReceiverId, @Text
                WHERE EXISTS
                (
                    SELECT 1
                    FROM Users sender
                    INNER JOIN Users receiver ON receiver.Id = @ReceiverId
                    WHERE sender.Id = @SenderId
                      AND
                      (
                          (LOWER(LTRIM(RTRIM(sender.Role))) = 'user'
                           AND LOWER(LTRIM(RTRIM(receiver.Role))) = 'nutrition')
                          OR
                          (LOWER(LTRIM(RTRIM(sender.Role))) = 'nutrition'
                           AND LOWER(LTRIM(RTRIM(receiver.Role))) = 'user')
                      )
                )";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);

            cmd.Parameters.AddWithValue("@SenderId", senderId);
            cmd.Parameters.AddWithValue("@ReceiverId", receiverId);
            cmd.Parameters.Add("@Text", System.Data.SqlDbType.NVarChar, 1000).Value = text;

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        // Gets every message between two people, oldest first
        public async Task<List<ChatMessage>> GetConversationAsync(int userA, int userB)
        {
            await CreateTableAsync();

            List<ChatMessage> messages = new();

            string query = @"
                SELECT m.Id, m.SenderId, m.ReceiverId, m.MessageText, m.SentAt,
                       u.FullName AS SenderName
                FROM Messages m
                JOIN Users u ON u.Id = m.SenderId
                WHERE (m.SenderId = @A AND m.ReceiverId = @B)
                   OR (m.SenderId = @B AND m.ReceiverId = @A)
                ORDER BY m.SentAt, m.Id";

            await using SqlConnection con = new(_connectionString);
            await using SqlCommand cmd = new(query, con);

            cmd.Parameters.AddWithValue("@A", userA);
            cmd.Parameters.AddWithValue("@B", userB);

            await con.OpenAsync();
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                messages.Add(new ChatMessage
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    SenderId = Convert.ToInt32(reader["SenderId"]),
                    ReceiverId = Convert.ToInt32(reader["ReceiverId"]),
                    MessageText = reader["MessageText"].ToString()!,
                    SentAt = Convert.ToDateTime(reader["SentAt"]),
                    SenderName = reader["SenderName"].ToString()!
                });
            }

            return messages;
        }
    }
}
