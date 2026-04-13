namespace CyberSecBot.UI
{
    /// <summary>
    /// Handles all visual display output: ASCII art, banners, dividers, and coloured text.
    /// </summary>
    public static class DisplayService
    {
        // ─── Colour Palette ───────────────────────────────────────────────────────

        public static readonly ConsoleColor PrimaryColor   = ConsoleColor.Cyan;
        public static readonly ConsoleColor AccentColor    = ConsoleColor.Green;
        public static readonly ConsoleColor WarningColor   = ConsoleColor.Yellow;
        public static readonly ConsoleColor ErrorColor     = ConsoleColor.Red;
        public static readonly ConsoleColor SubtleColor    = ConsoleColor.DarkGray;
        public static readonly ConsoleColor BotNameColor   = ConsoleColor.Magenta;

        // ─── ASCII Logo ───────────────────────────────────────────────────────────

        /// <summary>
        /// Displays the cybersecurity-themed ASCII art logo on launch.
        /// </summary>
        public static void ShowLogo()
        {
            Console.Clear();
            Console.ForegroundColor = PrimaryColor;

            string[] logo = new string[]
            {
                @"  ╔══════════════════════════════════════════════════════════════════╗",
                @"  ║                                                                  ║",
                @"  ║    ██████╗██╗   ██╗██████╗ ███████╗██████╗    ██████╗ ████████╗ ║",
                @"  ║   ██╔════╝╚██╗ ██╔╝██╔══██╗██╔════╝██╔══██╗  ██╔══██╗╚══██╔══╝ ║",
                @"  ║   ██║      ╚████╔╝ ██████╔╝█████╗  ██████╔╝  ██████╔╝   ██║    ║",
                @"  ║   ██║       ╚██╔╝  ██╔══██╗██╔══╝  ██╔══██╗  ██╔══██╗   ██║    ║",
                @"  ║   ╚██████╗   ██║   ██████╔╝███████╗██║  ██║  ██████╔╝   ██║    ║",
                @"  ║    ╚═════╝   ╚═╝   ╚═════╝ ╚══════╝╚═╝  ╚═╝  ╚═════╝    ╚═╝    ║",
                @"  ║                                                                  ║",
                @"  ║          🔒  A W A R E N E S S   C H A T B O T  🔒             ║",
                @"  ║                                                                  ║",
                @"  ║        Protecting You in the Digital World, One Tip at a Time   ║",
                @"  ║                                                                  ║",
                @"  ╚══════════════════════════════════════════════════════════════════╝",
            };

            foreach (string line in logo)
            {
                Console.WriteLine(line);
                Thread.Sleep(40); // staggered reveal effect
            }

            Console.ResetColor();
            Console.WriteLine();
        }

        // ─── Welcome Banner ───────────────────────────────────────────────────────

        /// <summary>
        /// Displays a text-based welcome banner after the voice greeting.
        /// </summary>
        public static void ShowWelcomeBanner()
        {
            Console.ForegroundColor = AccentColor;
            PrintDivider('═', 70);
            PrintCentered("  Welcome to the Cybersecurity Awareness Bot  ", 70);
            PrintDivider('═', 70);
            Console.ResetColor();
            Console.WriteLine();

            WriteColored("  Topics you can ask about:", PrimaryColor);
            Console.WriteLine();
            string[] topics =
            {
                "  🔑  Password Safety",
                "  🎣  Phishing Attacks",
                "  🌐  Safe Browsing",
                "  🛡️   General Security Tips",
                "  ❓  How to use this bot"
            };
            foreach (string topic in topics)
            {
                Console.ForegroundColor = AccentColor;
                Console.WriteLine(topic);
                Thread.Sleep(30);
            }

            Console.ResetColor();
            Console.WriteLine();
            PrintDivider('─', 70);
            Console.WriteLine();
        }

        // ─── Personalised Greeting ────────────────────────────────────────────────

        /// <summary>
        /// Displays a personalised greeting once the user's name is known.
        /// </summary>
        public static void ShowPersonalisedGreeting(string name)
        {
            Console.WriteLine();
            Console.ForegroundColor = BotNameColor;
            Console.Write("  🤖 CyberBot: ");
            Console.ResetColor();
            TypeWrite($"Great to meet you, {name}! I'm your Cybersecurity Awareness assistant.");
            Console.WriteLine();
            Console.ForegroundColor = BotNameColor;
            Console.Write("  🤖 CyberBot: ");
            Console.ResetColor();
            TypeWrite("Feel free to ask me anything about staying safe online.");
            Console.WriteLine();
            PrintDivider('─', 70);
            Console.WriteLine();
        }

        // ─── Chat Message Rendering ───────────────────────────────────────────────

        /// <summary>
        /// Prints the bot's response with a typing animation and colour.
        /// </summary>
        public static void ShowBotResponse(string message, ConsoleColor color = ConsoleColor.Cyan)
        {
            Console.WriteLine();
            Console.ForegroundColor = BotNameColor;
            Console.Write("  🤖 CyberBot: ");
            Console.ForegroundColor = color;
            TypeWrite(message);
            Console.ResetColor();
            Console.WriteLine();
            PrintDivider('·', 70);
            Console.WriteLine();
        }

        /// <summary>
        /// Prints the user's input prompt label.
        /// </summary>
        public static void ShowUserPrompt(string name)
        {
            Console.ForegroundColor = AccentColor;
            Console.Write($"  👤 {name}: ");
            Console.ResetColor();
        }

        // ─── Error / Validation Messages ──────────────────────────────────────────

        /// <summary>
        /// Displays an input validation warning.
        /// </summary>
        public static void ShowValidationError(string message)
        {
            Console.WriteLine();
            Console.ForegroundColor = WarningColor;
            Console.WriteLine($"  ⚠️  {message}");
            Console.ResetColor();
            Console.WriteLine();
        }

        /// <summary>
        /// Displays the farewell message when the user exits.
        /// </summary>
        public static void ShowFarewell(string name)
        {
            Console.WriteLine();
            Console.ForegroundColor = PrimaryColor;
            PrintDivider('═', 70);
            PrintCentered($"  Stay safe online, {name}! Goodbye!  ", 70);
            PrintDivider('═', 70);
            Console.ResetColor();
            Console.WriteLine();
        }

        // ─── Utility Helpers ──────────────────────────────────────────────────────

        /// <summary>
        /// Simulates a typing effect by printing one character at a time.
        /// </summary>
        public static void TypeWrite(string message, int delayMs = 18)
        {
            foreach (char c in message)
            {
                Console.Write(c);
                Thread.Sleep(delayMs);
            }
            Console.WriteLine();
        }

        /// <summary>
        /// Prints a horizontal divider using the given character, repeated to the given width.
        /// </summary>
        public static void PrintDivider(char ch, int width)
        {
            Console.ForegroundColor = SubtleColor;
            Console.WriteLine("  " + new string(ch, width));
            Console.ResetColor();
        }

        /// <summary>
        /// Prints text centred within the given width.
        /// </summary>
        public static void PrintCentered(string text, int width)
        {
            int padding = (width - text.Length) / 2;
            Console.ForegroundColor = AccentColor;
            Console.WriteLine(new string(' ', Math.Max(0, padding)) + text);
            Console.ResetColor();
        }

        /// <summary>
        /// Writes text in a specified colour, then resets the console colour.
        /// </summary>
        public static void WriteColored(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }
}
