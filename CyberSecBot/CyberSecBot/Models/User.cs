namespace CyberSecBot.Models
{
    /// <summary>
    /// Represents a user interacting with the chatbot.
    /// Uses automatic properties to store user session data.
    /// </summary>
    public class User
    {
        // Automatic properties
        public string Name { get; set; }
        public DateTime SessionStartTime { get; set; }
        public int MessageCount { get; set; }

        /// <summary>
        /// Initialises a new User with the provided name.
        /// </summary>
        public User(string name)
        {
            Name = name;
            SessionStartTime = DateTime.Now;
            MessageCount = 0;
        }

        /// <summary>
        /// Returns a display-friendly capitalised version of the user's name.
        /// </summary>
        public string DisplayName =>
            string.IsNullOrWhiteSpace(Name)
                ? "Friend"
                : char.ToUpper(Name[0]) + Name.Substring(1).ToLower();

        /// <summary>
        /// Increments the message counter each time the user sends a message.
        /// </summary>
        public void IncrementMessageCount() => MessageCount++;
    }
}
