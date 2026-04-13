using CyberSecBot.Models;
using CyberSecBot.UI;

namespace CyberSecBot.Services
{
    /// <summary>
    /// Orchestrates the main chat loop: reads user input, matches responses, and drives conversation flow.
    /// </summary>
    public class ChatService
    {
        // ── Automatic Properties ───────────────────────────────────────────────────

        private User CurrentUser { get; set; }
        private List<ChatResponse> Responses { get; set; }
        private bool IsRunning { get; set; }

        // ─── Constructor ──────────────────────────────────────────────────────────

        /// <summary>
        /// Initialises the ChatService with a User object and loads all responses.
        /// </summary>
        public ChatService(string userName)
        {
            CurrentUser = new User(userName);
            Responses = ResponseRepository.GetAllResponses();
            IsRunning = true;
        }

        // ─── Main Chat Loop ───────────────────────────────────────────────────────

        /// <summary>
        /// Starts the interactive chat session. Runs until the user types an exit command.
        /// </summary>
        public void StartChat()
        {
            ShowChatInstructions();

            while (IsRunning)
            {
                // 1. Get user input
                string? input = UserInteractionService.GetChatInput(CurrentUser.DisplayName);

                // 2. Handle empty input
                if (string.IsNullOrWhiteSpace(input))
                {
                    DisplayService.ShowBotResponse(
                        ResponseRepository.GetEmptyInputResponse(),
                        ConsoleColor.Yellow
                    );
                    continue;
                }

                // 3. Check for exit command
                if (UserInteractionService.IsExitCommand(input))
                {
                    IsRunning = false;
                    DisplayService.ShowFarewell(CurrentUser.DisplayName);
                    break;
                }

                // 4. Increment message count on the User model
                CurrentUser.IncrementMessageCount();

                // 5. Find and display a matching response
                ProcessInput(input);
            }
        }

        // ─── Input Processing ─────────────────────────────────────────────────────

        /// <summary>
        /// Matches the user's input against all known responses.
        /// Falls back to the default response if no match is found.
        /// </summary>
        private void ProcessInput(string input)
        {
            // Search for a matching response
            ChatResponse? matched = FindResponse(input);

            if (matched != null)
            {
                DisplayService.ShowBotResponse(matched.Response, matched.ResponseColor);
            }
            else
            {
                // No match found — show the default "didn't understand" response
                DisplayService.ShowBotResponse(
                    ResponseRepository.GetDefaultResponse(),
                    ConsoleColor.Yellow
                );
            }
        }

        /// <summary>
        /// Iterates through all ChatResponse objects and returns the first match.
        /// Returns null if no response matches the input.
        /// </summary>
        private ChatResponse? FindResponse(string input)
        {
            foreach (ChatResponse response in Responses)
            {
                if (response.IsTriggeredBy(input))
                    return response;
            }
            return null;
        }

        // ─── Helpers ──────────────────────────────────────────────────────────────

        /// <summary>
        /// Displays a brief hint about how to use the chat and how to exit.
        /// </summary>
        private void ShowChatInstructions()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  💡 Type your question and press Enter. Type 'exit' or 'bye' to quit.\n");
            Console.ResetColor();
        }
    }
}
