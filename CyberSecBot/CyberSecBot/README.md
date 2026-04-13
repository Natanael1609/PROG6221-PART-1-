# 🔒 CyberSecBot — Cybersecurity Awareness Chatbot

A C# console application that educates users about online safety through an interactive chatbot interface.

---

## 📁 Project Structure

```
CyberSecBot/
├── Program.cs                        ← Entry point
├── CyberSecBot.csproj
├── Models/
│   ├── User.cs                       ← User model with auto-properties
│   └── ChatResponse.cs               ← Response model with keyword matching
├── Services/
│   ├── AudioService.cs               ← WAV voice greeting playback
│   ├── ChatService.cs                ← Main conversation loop
│   ├── ResponseRepository.cs         ← All predefined responses
│   └── UserInteractionService.cs     ← Input collection & validation
├── UI/
│   └── DisplayService.cs             ← ASCII art, colours, typing effect
├── Assets/
│   ├── greeting.wav                  ← ⚠️ You must record and add this!
│   └── README.md
└── .github/
    └── workflows/
        └── dotnet-ci.yml             ← GitHub Actions CI workflow
```

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Windows (for voice playback via `System.Media.SoundPlayer`)

### Running the Application

```bash
cd CyberSecBot
dotnet run
```

### Adding the Voice Greeting

1. Record a short WAV file (see `Assets/README.md` for instructions).
2. Save it as `Assets/greeting.wav`.
3. The app will play it automatically on startup.

---

## 💬 Chatbot Topics

| Topic | Example Questions |
|-------|-----------------|
| Password Safety | "How do I create a strong password?" |
| Phishing | "What is phishing?" / "How do I spot a scam email?" |
| Safe Browsing | "How do I browse safely?" |
| 2FA | "What is two-factor authentication?" |
| Malware | "How do I protect against malware?" / "What is ransomware?" |
| Public Wi-Fi | "Is public Wi-Fi safe?" |
| VPN | "Should I use a VPN?" |
| General | "What can you help with?" / "How are you?" |

Type `exit`, `quit`, or `bye` to end the session.

---

## 🔄 GitHub Commit Guide (Minimum 6 Commits)

Use the following commit messages as a guide:

| # | Commit Message |
|---|---------------|
| 1 | `Initial commit: Set up project structure and main files` |
| 2 | `Added ASCII logo and DisplayService with colour formatting` |
| 3 | `Implemented User and ChatResponse models with auto-properties` |
| 4 | `Added voice greeting playback via AudioService` |
| 5 | `Built ResponseRepository with cybersecurity topic responses` |
| 6 | `Added input validation and ChatService conversation loop` |
| 7 | `Set up GitHub Actions CI workflow for automated build checks` |

---

## ✅ CI/CD — GitHub Actions

The workflow file at `.github/workflows/dotnet-ci.yml` automatically:
1. Restores NuGet packages
2. Builds the project in Release mode
3. Verifies the build artifact exists

It runs on every push and pull request to `main`.

---

## 📋 Assignment Checklist

- [x] Voice greeting (WAV via System.Media.SoundPlayer)
- [x] ASCII art logo displayed on launch
- [x] User name input with personalised greeting
- [x] Basic conversational responses (How are you, What's your purpose, Help)
- [x] Cybersecurity responses: passwords, phishing, safe browsing, 2FA, malware, Wi-Fi, VPN
- [x] Input validation (empty input, invalid names, unrecognised queries)
- [x] Coloured console output with dividers and typing effect
- [x] Code separated into Models, Services, and UI namespaces
- [x] GitHub Actions CI workflow
