# Blackjack Game

A simple Blackjack game implemented in C# using SDL2 for rendering and input handling (UI is drawn directly in the window).

## Gameplay

- Start with $1,000 balance
- Place bets using number keys (1-9, 0) and press ENTER
- Hit (H key) or Stand (S key) to play your hand
- Dealer automatically plays according to standard Blackjack rules (hits on 16, stands on 17+)
- Win conditions:
  - Blackjack (21 with 2 cards): 1.5x payout
  - Beat dealer's hand: 2x payout
  - Push (tie): 1x payout (money back)
- Lose condition: Bust (go over 21) or lose to dealer

## Controls

- **Number Keys (1-9, 0)**: Enter bet amount
- **ENTER**: Confirm bet or next hand
- **H**: Hit (during player turn)
- **S**: Stand (during player turn)
- **D**: Double Down (first two cards only, if balance allows)
- **P**: Split (only when your first two cards have the same rank, and balance allows a second bet)
- **I**: Take Insurance (only when dealer shows an Ace)
- **N**: Decline Insurance (only when dealer shows an Ace)
- **V**: Use Peek powerup
- **C**: Use Swap powerup, then choose the card number
- **X**: Use Freeze powerup
- **BACKSPACE**: Delete last digit of bet
- **Mouse**: Click on the on-screen buttons (Deal/Hit/Stand/Double)
- **R**: Restart / New game (also available as an on-screen button on the bet screen)
- **QQQQQQ**: Debug mode
- **ESC/CLOSE**: Quit game
