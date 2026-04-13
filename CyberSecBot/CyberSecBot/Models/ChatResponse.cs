namespace CyberSecBot.Models
{
    /// <summary>
    /// Represents a single chatbot response entry with a keyword trigger and reply text.
    /// Uses automatic properties for clean data binding.
    /// </summary>
    public class ChatResponse
    {
        // Automatic properties
        public string[] Keywords { get; set; }
        public string Response { get; set; }
        public ConsoleColor ResponseColor { get; set; }

        /// <summary>
        /// Initialises a ChatResponse with trigger keywords, a reply, and optional colour.
        /// </summary>
        public ChatResponse(string[] keywords, string response, ConsoleColor color = ConsoleColor.Cyan)
        {
            Keywords = keywords;
            Response = response;
            ResponseColor = color;
        }

        /// <summary>
        /// Checks whether any of the keywords appear in the user's input (case-insensitive).
        /// </summary>
        public bool IsTriggeredBy(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;

            string lowerInput = input.ToLower().Trim();
            foreach (string keyword in Keywords)
            {
                if (lowerInput.Contains(keyword.ToLower()))
                    return true;
            }
            return false;
        }
    }
}
