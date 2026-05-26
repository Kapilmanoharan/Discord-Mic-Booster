# Discord MicBooster

Real-time microphone processing application for Discord.

Features:
- Mic capture
- Gain processing
- Compressor
- Makeup gain
- Limiter
- VB-Cable integration
- Discord routing

Architecture:

Mic
↓
Capture
↓
Gain
↓
Compressor
↓
Makeup Gain
↓
Limiter
↓
VB-Cable
↓
Discord

Requirements:
- .NET 8
- VB-Cable

Run:
1. Install VB-Cable
2. Open app
3. Select CABLE Output in Discord
