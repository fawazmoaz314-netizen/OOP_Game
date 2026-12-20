SPACE SHOOTER  -  C# Windows Forms (OOP project)
=================================================

HOW TO OPEN
1. Extract the ZIP.
2. Double-click SpaceShooter.sln (Visual Studio 2022 with ".NET desktop development" workload).
3. Press F5 (Start). Needs the .NET 8 SDK (included with VS 2022 17.8 or newer).

THE 3 PAGES
  1. StartForm  - title page: pilot name, PLAY / EXIT, controls + enemy + power-up guide, high score
  2. GameForm   - the game (levels, lives, enemies, boss, power-ups, sound, pause)
  3. ScoreForm  - final score, statistics (kills, accuracy, time) and saved TOP-10 leaderboard

CONTROLS
  Arrow keys / WASD = move     SPACE (hold) = shoot
  P = pause    M = mute    ESC = back to menu

GAMEPLAY
  - Blue Scout   : 10 pts, fast, 1 hit
  - Gold Destroyer: 30 pts, several hits, shoots at you (may drop power-ups)
  - BOSS every 3rd level (big gold ship, 300 pts, 3-way shots)
  - Every 250 points = next level (enemies get faster / spawn more)
  - Green "+" = extra life, Gold "R" = rapid fire for 8 seconds
  - 3 lives (max 5). After a hit you are invincible for 2 seconds.

OOP STRUCTURE (for viva)
  Models/    GameObject (abstract base) -> Player, Enemy, Bullet, PowerUp
             Explosion, Star
  Managers/  Assets (images), SoundManager (WAV), ScoreManager (file handling), GameResult
  Forms/     StartForm, GameForm, ScoreForm, Ui (shared drawing helpers)
  Program.cs controls page flow: Start -> Game -> Score -> (Play again | Menu | Exit)

Concepts used: inheritance, polymorphism (virtual Draw), encapsulation, enums,
collections (List<T>), events/timers, GDI+ drawing, file I/O, LINQ.

Scores are stored in: %LocalAppData%\SpaceShooter\scores.txt
