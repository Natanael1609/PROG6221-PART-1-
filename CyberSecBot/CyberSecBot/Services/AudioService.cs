namespace CyberSecBot.Services
{
    /// <summary>
    /// Handles audio playback for the voice greeting feature.
    /// Uses System.Media.SoundPlayer (Windows) with a graceful fallback for other platforms.
    /// </summary>
    public static class AudioService
    {
        // Path to the WAV greeting file, relative to the executable
        private static readonly string GreetingFilePath = "Assets/greeting.wav";

        /// <summary>
        /// Attempts to play the voice greeting WAV file.
        /// Prints an informative message regardless of playback success.
        /// </summary>
        public static void PlayGreeting()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n  🔊 Playing voice greeting...");
            Console.ResetColor();

            try
            {
                if (!File.Exists(GreetingFilePath))
                {
                    // File missing — show friendly notice instead of crashing
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("  [Voice greeting file not found. Place 'greeting.wav' in the Assets folder.]");
                    Console.ResetColor();
                    Thread.Sleep(500);
                    return;
                }

#if WINDOWS
                // System.Media.SoundPlayer is Windows-only
                using var player = new System.Media.SoundPlayer(GreetingFilePath);
                player.PlaySync(); // PlaySync waits until the audio finishes
#else
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("  [Voice playback is supported on Windows only. Skipping audio on this platform.]");
                Console.ResetColor();
                Thread.Sleep(500);
#endif
            }
            catch (Exception ex)
            {
                // Non-fatal: audio failure should never crash the chatbot
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine($"  [Audio playback error: {ex.Message}]");
                Console.ResetColor();
                Thread.Sleep(500);
            }
        }
    }
}
