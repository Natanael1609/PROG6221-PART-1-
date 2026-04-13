using CyberSecBot.UI;

namespace CyberSecBot.Services
{
    /// <summary>
    /// Manages user input collection and basic input validation.
    /// </summary>
    public static class UserInteractionService
    {
        /// <summary>
        /// Prompts the user to enter their name, validates it, and returns a clean version.
        /// Loops until a valid (non-empty, letters-only) name is provided.
        /// </summary>
        public static string GetUserName()
        {
            string? name = null;

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("  🤖 CyberBot: ");
                Console.ResetColor();
                DisplayService.TypeWrite("Before we begin, what's your name?");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("  👤 You: ");
                Console.ResetColor();

                name = Console.ReadLine();

                // ── Validation ──────────────────────────────────────────────────
                if (string.IsNullOrWhiteSpace(name))
                {
                    DisplayService.ShowValidationError("Name cannot be empty. Please enter your name.");
                    continue;
                }

                // Strip leading/trailing whitespace for a clean value
                name = name.Trim();

                if (name.Length < 2)
                {
                    DisplayService.ShowValidationError("That name seems too short. Please enter at least 2 characters.");
                    continue;
                }

                if (!IsAlphaWithSpaces(name))
                {
                    DisplayService.ShowValidationError("Please enter a valid name using letters only.");
                    continue;
                }

                break; // Valid name — exit loop
            }

            return name!;
        }

        /// <summary>
        /// Reads a line of user chat input and validates it is not empty or whitespace.
        /// Returns null if the user types an exit command.
        /// </summary>
        public static string? GetChatInput(string userName)
        {
            DisplayService.ShowUserPrompt(userName);
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return string.Empty; // Signal empty input — caller handles messaging

            return input.Trim();
        }

        /// <summary>
        /// Returns true if the string contains only letters and spaces (suitable for names).
        /// </summary>
        private static bool IsAlphaWithSpaces(string value)
        {
            foreach (char c in value)
            {
                if (!char.IsLetter(c) && c != ' ')
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Checks whether the given input is an exit/quit command.
        /// </summary>
        public static bool IsExitCommand(string input)
        {
            string lower = input.ToLower().Trim();
            return lower is "exit" or "quit" or "bye" or "goodbye" or "q";
        }
    }
}
