# Assets Folder

This folder contains media assets used by the CyberSecBot application.

## greeting.wav — Voice Greeting File

Place your recorded voice greeting here as `greeting.wav`.

### Recording Instructions

1. Open any audio recording app (e.g. Voice Recorder on Windows, QuickTime on Mac).
2. Record a short message such as:

   > "Hello! Welcome to the Cybersecurity Awareness Bot.
   >  I'm here to help you stay safe online.
   >  Let's get started!"

3. Export or save the file in **WAV format** (not MP3 or M4A).
4. Name the file exactly: `greeting.wav`
5. Place it in this `Assets/` folder.

### Why WAV?

`System.Media.SoundPlayer` in C# natively supports the WAV format without any
additional libraries. It is the most compatible choice for Windows console
applications.

### Fallback Behaviour

If `greeting.wav` is not found, the application will display a friendly notice
and continue loading normally — no crash will occur.
