# Chicken Cadets

Un joc simplu inspirat de Chicken Invaders, implementat in C# cu SDL prin scheletul primit.

## Rulare

```powershell
dotnet run
```

## Audio

Pune fisierele MP3 sau WAV in `Assets/Audio` cu aceste nume:

- `background.mp3` sau `background.wav`: muzica de fundal
- `shot.mp3` sau `shot.wav`: sunetul pentru gloante
- `chicken-kill.mp3` sau `chicken-kill.wav`: sunetul cand omori o gaina

## Controale

- `A` / `Left Arrow`: miscare la stanga
- `D` / `Right Arrow`: miscare la dreapta
- `Space`: trage
- `R` sau `Enter`: restart dupa game over/victorie
- `Escape`: inchide jocul

## Ce contine

- game loop input -> update -> render
- 3 nivele cu inamici mai multi si mai agresivi
- conditie de victorie dupa nivelul 3
- conditie de pierdere cand se termina vietile sau inamicii ajung la jucator
- scor si high-score persistat in `high-score.txt`
- OOP cu interfata `IEntity`, clasa de baza `Entity`, mostenire pentru player/inamici/proiectile
- LINQ, generics, pattern matching, async/await si exceptie custom pentru high-score
