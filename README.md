# Jackpot — Unity Slot Machine

A fully playable 2D slot machine simulation developed in Unity as part of the Unity Developer Internship assignment for Underpin Technology.

The project focuses on smooth reel animations, randomized outcomes, modular architecture, responsive UI and WebGL compatibility. All gameplay uses virtual credits only.

## Game Features

- Three independently spinning reels with sequential stopping.
- Randomized symbol outcomes.
- Center-row winning combination detection.
- Configurable payout multipliers.
- Virtual credit and bet management.
- Interactive animated lever and spin button.
- Winning visual effects and audio feedback.
- Interactive paytable.
- Sound toggle.
- Insufficient credits detection and restart functionality.
- Protection against duplicate spin requests.

## Winning Combinations

Match three identical symbols on the center row to win.

| Symbol | Payout Multiplier |
|---|---:|
| Seven | 40x |
| Bell | 12x |
| BAR | 8x |
| Cherry | 4x |

Payout = Bet × Multiplier

## How to Play

1. Start with 1,000 virtual credits.
2. Adjust the bet using the plus and minus buttons.
3. Press SPIN or click the machine lever.
4. Wait for all three reels to stop.
5. Match three identical symbols on the center row to receive a payout.
6. Use the paytable to view winning combinations.
7. Restart the game when insufficient credits remain.

## Technical Architecture

The project follows object-oriented programming principles with separate responsibilities for gameplay logic, presentation, animation and audio.

| Component | Responsibility |
|---|---|
| SlotGameManager | Main gameplay flow |
| ReelController | Reel movement and symbol display |
| OutcomeGenerator | Randomized outcomes |
| PayoutCalculator | Winning combination evaluation |
| CreditManager | Credit and bet management |
| SymbolData | Configurable symbol information |
| SlotUIController | Gameplay UI updates |
| SlotAudioManager | Audio management |
| LeverController | Interactive lever |
| PaytableController | Payout information |
| GameOverController | Game-over and restart functionality |
| WinEffectsController | Winning visual feedback |

## Development Approach

The project was developed incrementally, starting with the machine layout and reel system, followed by randomized outcomes, winning logic, credit management, user interface and audio.

The gameplay logic is separated from the reel presentation to
