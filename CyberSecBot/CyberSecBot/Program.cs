using CyberSecBot.Services;
using CyberSecBot.UI;

namespace CyberSecBot
{
    /// <summary>
    /// Entry point for the Cybersecurity Awareness Chatbot application.
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            // Display ASCII art logo and header
            DisplayService.ShowLogo();

            // Play voice greeting (WAV file)
            AudioService.PlayGreeting();

            // Show welcome banner
            DisplayService.ShowWelcomeBanner();

            // Get the user's name and greet them personally
            string userName = UserInteractionService.GetUserName();
            DisplayService.ShowPersonalisedGreeting(userName);

            // Start the main chat loop
            ChatService chatService = new ChatService(userName);
            chatService.StartChat();
        }
    }
}
