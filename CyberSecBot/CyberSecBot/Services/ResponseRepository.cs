using CyberSecBot.Models;

namespace CyberSecBot.Services
{
    /// <summary>
    /// Stores and manages all predefined chatbot responses.
    /// Responses are grouped by cybersecurity topic and conversational queries.
    /// </summary>
    public static class ResponseRepository
    {
        /// <summary>
        /// Returns the full list of ChatResponse objects the bot can match against.
        /// </summary>
        public static List<ChatResponse> GetAllResponses()
        {
            return new List<ChatResponse>
            {
                // ── Conversational / Meta ──────────────────────────────────────────

                new ChatResponse(
                    keywords: new[] { "how are you", "how're you", "how do you do" },
                    response: "I'm fully operational and running my security protocols! 😄 " +
                              "Thanks for asking. I'm here and ready to help you stay safe online. " +
                              "What would you like to know?",
                    color: ConsoleColor.Cyan
                ),

                new ChatResponse(
                    keywords: new[] { "your purpose", "what do you do", "what are you", "who are you" },
                    response: "I'm the Cybersecurity Awareness Bot! 🤖🔒\n" +
                              "  My purpose is to educate you about staying safe in the digital world.\n" +
                              "  I can answer questions about passwords, phishing, safe browsing, and more.\n" +
                              "  Think of me as your personal online safety guide!",
                    color: ConsoleColor.Cyan
                ),

                new ChatResponse(
                    keywords: new[] { "what can i ask", "what can you help", "topics", "help" },
                    response: "Great question! Here's what I can help you with:\n\n" +
                              "  🔑  Password Safety   — Tips for creating and managing strong passwords\n" +
                              "  🎣  Phishing          — How to spot and avoid phishing scams\n" +
                              "  🌐  Safe Browsing     — Best practices for browsing the web securely\n" +
                              "  🛡️   Two-Factor Auth   — Why and how to enable 2FA\n" +
                              "  🦠  Malware           — How to protect yourself from malicious software\n" +
                              "  📶  Public Wi-Fi      — Staying safe on public networks\n\n" +
                              "  Just ask me about any of these topics!",
                    color: ConsoleColor.Green
                ),

                // ── Password Safety ────────────────────────────────────────────────

                new ChatResponse(
                    keywords: new[] { "password", "passwords", "passphrase", "credentials" },
                    response: "🔑  PASSWORD SAFETY TIPS:\n\n" +
                              "  ✅  Use at least 12 characters — longer is stronger!\n" +
                              "  ✅  Combine uppercase, lowercase, numbers, and symbols (e.g. P@ssw0rd! — but be more creative!)\n" +
                              "  ✅  Use a unique password for EVERY account — never reuse passwords.\n" +
                              "  ✅  Consider a passphrase: 'BlueCoffee!Runs@Night' is both memorable and strong.\n" +
                              "  ✅  Use a trusted password manager (e.g. Bitwarden, 1Password) to store them safely.\n" +
                              "  ❌  Never use personal info like your name, birthday, or pet's name.\n" +
                              "  ❌  Never share your password with anyone — not even IT support!",
                    color: ConsoleColor.Yellow
                ),

                // ── Phishing ───────────────────────────────────────────────────────

                new ChatResponse(
                    keywords: new[] { "phishing", "phish", "scam email", "fake email", "suspicious email" },
                    response: "🎣  PHISHING AWARENESS:\n\n" +
                              "  Phishing is when attackers pretend to be a trusted person/company to steal your info.\n\n" +
                              "  HOW TO SPOT A PHISHING EMAIL:\n" +
                              "  🚩  Urgent language: 'Act NOW or your account will be closed!'\n" +
                              "  🚩  Sender address doesn't match the company (e.g. support@amaz0n-help.com)\n" +
                              "  🚩  Suspicious links — hover before clicking to see the real URL\n" +
                              "  🚩  Requests for passwords, credit card numbers, or personal data\n" +
                              "  🚩  Poor spelling and grammar\n\n" +
                              "  WHAT TO DO:\n" +
                              "  ✅  Do NOT click links or download attachments from unknown senders.\n" +
                              "  ✅  Report phishing emails to your IT department or email provider.\n" +
                              "  ✅  When in doubt, go directly to the official website — don't use the link.",
                    color: ConsoleColor.Red
                ),

                // ── Safe Browsing ──────────────────────────────────────────────────

                new ChatResponse(
                    keywords: new[] { "safe browsing", "browsing", "browse", "internet safety", "website" },
                    response: "🌐  SAFE BROWSING TIPS:\n\n" +
                              "  ✅  Always check for HTTPS (the padlock 🔒) before entering personal info.\n" +
                              "  ✅  Keep your browser and extensions updated to patch security vulnerabilities.\n" +
                              "  ✅  Use a reputable ad-blocker to reduce exposure to malicious ads.\n" +
                              "  ✅  Be cautious of pop-ups claiming your device is infected — they're usually fake.\n" +
                              "  ✅  Clear cookies and browsing history regularly.\n" +
                              "  ❌  Avoid downloading software from unofficial or unknown websites.\n" +
                              "  ❌  Don't ignore browser security warnings about unsafe sites.",
                    color: ConsoleColor.Cyan
                ),

                // ── Two-Factor Authentication ──────────────────────────────────────

                new ChatResponse(
                    keywords: new[] { "two factor", "2fa", "multi factor", "mfa", "authentication", "authenticator" },
                    response: "🛡️   TWO-FACTOR AUTHENTICATION (2FA):\n\n" +
                              "  2FA adds an extra layer of security beyond just your password.\n" +
                              "  Even if a hacker gets your password, they still can't log in without the second factor.\n\n" +
                              "  TYPES OF 2FA:\n" +
                              "  📱  Authenticator App (most secure) — Google Authenticator, Microsoft Authenticator\n" +
                              "  📩  SMS Code — A code sent to your phone (better than nothing!)\n" +
                              "  🔑  Hardware Key — Physical device like a YubiKey (most secure for high-risk accounts)\n\n" +
                              "  ✅  Enable 2FA on ALL important accounts: email, banking, social media.",
                    color: ConsoleColor.Green
                ),

                // ── Malware ────────────────────────────────────────────────────────

                new ChatResponse(
                    keywords: new[] { "malware", "virus", "ransomware", "spyware", "trojan", "antivirus" },
                    response: "🦠  MALWARE PROTECTION:\n\n" +
                              "  Malware is malicious software designed to harm, spy on, or extort you.\n\n" +
                              "  COMMON TYPES:\n" +
                              "  🔴  Virus       — Spreads by infecting other files\n" +
                              "  🔴  Ransomware  — Encrypts your files and demands payment\n" +
                              "  🔴  Spyware     — Secretly monitors your activity\n" +
                              "  🔴  Trojan      — Disguised as legitimate software\n\n" +
                              "  HOW TO PROTECT YOURSELF:\n" +
                              "  ✅  Install reputable antivirus software and keep it updated.\n" +
                              "  ✅  Keep your OS and apps updated — patches close security holes.\n" +
                              "  ✅  Back up your data regularly (use the 3-2-1 rule).\n" +
                              "  ❌  Never open attachments or run files from unknown sources.",
                    color: ConsoleColor.Red
                ),

                // ── Public Wi-Fi ───────────────────────────────────────────────────

                new ChatResponse(
                    keywords: new[] { "wifi", "wi-fi", "public wifi", "public network", "hotspot" },
                    response: "📶  PUBLIC WI-FI SAFETY:\n\n" +
                              "  Public Wi-Fi networks are a major target for hackers (man-in-the-middle attacks).\n\n" +
                              "  ✅  Use a VPN (Virtual Private Network) to encrypt your traffic.\n" +
                              "  ✅  Only visit HTTPS websites on public networks.\n" +
                              "  ✅  Turn off file sharing and AirDrop on public networks.\n" +
                              "  ❌  Avoid banking or shopping on public Wi-Fi.\n" +
                              "  ❌  Don't connect to networks with suspicious names (e.g. 'Free Airport WiFi').\n" +
                              "  ❌  Turn off auto-connect to Wi-Fi networks.",
                    color: ConsoleColor.Yellow
                ),

                // ── VPN ────────────────────────────────────────────────────────────

                new ChatResponse(
                    keywords: new[] { "vpn", "virtual private network", "privacy" },
                    response: "🔐  VPN & ONLINE PRIVACY:\n\n" +
                              "  A VPN encrypts your internet traffic and hides your IP address.\n\n" +
                              "  WHEN TO USE A VPN:\n" +
                              "  ✅  On public Wi-Fi networks\n" +
                              "  ✅  To prevent your ISP from seeing your browsing\n" +
                              "  ✅  When accessing sensitive work systems remotely\n\n" +
                              "  CHOOSING A VPN:\n" +
                              "  ✅  Choose providers with a strict no-logs policy (e.g. ProtonVPN, Mullvad).\n" +
                              "  ❌  Avoid free VPNs — many sell your data or inject ads.",
                    color: ConsoleColor.Cyan
                ),

                // ── Social Engineering ─────────────────────────────────────────────

                new ChatResponse(
                    keywords: new[] { "social engineering", "pretexting", "impersonation", "manipulation" },
                    response: "🧠  SOCIAL ENGINEERING:\n\n" +
                              "  Social engineering exploits human psychology rather than technical vulnerabilities.\n" +
                              "  Attackers manipulate people into revealing confidential information.\n\n" +
                              "  COMMON TACTICS:\n" +
                              "  🚩  Pretexting   — Creating a fake scenario to gain trust\n" +
                              "  🚩  Baiting      — Leaving infected USB drives for victims to find\n" +
                              "  🚩  Quid Pro Quo — Offering something in exchange for information\n\n" +
                              "  PROTECT YOURSELF:\n" +
                              "  ✅  Always verify identities before sharing information.\n" +
                              "  ✅  Be suspicious of unsolicited requests for sensitive data.",
                    color: ConsoleColor.Magenta
                ),
            };
        }

        /// <summary>
        /// The fallback response shown when no keyword match is found.
        /// </summary>
        public static string GetDefaultResponse() =>
            "🤔  I didn't quite understand that. Could you rephrase?\n" +
            "  Try asking about: passwords, phishing, safe browsing, 2FA, malware, Wi-Fi, or VPNs.\n" +
            "  You can also type 'help' to see all available topics.";

        /// <summary>
        /// The response shown when the user submits empty input.
        /// </summary>
        public static string GetEmptyInputResponse() =>
            "It looks like you didn't type anything! Please enter a question or type 'help' for topics.";
    }
}
