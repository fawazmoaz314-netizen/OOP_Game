using System;
using System.Windows.Forms;
using SpaceShooter.Forms;
using SpaceShooter.Managers;

namespace SpaceShooter
{
    internal static class Program
    {
        /// <summary>
        /// Flow of the application:
        ///   StartForm (menu)  ->  GameForm (gameplay)  ->  ScoreForm (results)  ->  back to menu / play again
        /// </summary>
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Assets.Load();
            SoundManager.Init();

            while (true)
            {
                // 1) STARTING PAGE
                using (var start = new StartForm())
                {
                    if (start.ShowDialog() != DialogResult.OK) break;   // Exit pressed
                    string player = start.PlayerName;

                    bool playAgain = true;
                    while (playAgain)
                    {
                        // 2) THE GAME
                        GameResult result;
                        using (var game = new GameForm(player))
                        {
                            game.ShowDialog();
                            result = game.Result;
                        }
                        if (result == null) break;          // player quit to menu with ESC

                        // 3) SCORE PAGE
                        using (var score = new ScoreForm(player, result))
                        {
                            score.ShowDialog();
                            if (score.ExitApp) { SoundManager.Shutdown(); return; }
                            playAgain = score.PlayAgain;
                        }
                    }
                }
            }
            SoundManager.Shutdown();
        }
    }
}
