using System;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;
using System.Text;

namespace SpaceShooter.Managers
{
    /// <summary>Plays WAV files through the Windows MCI API so several sounds can overlap.</summary>
    public static class SoundManager
    {
        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern int mciSendString(string command, StringBuilder ret, int retLen, IntPtr hwnd);

        private static readonly string[] Names = { "shoot", "explosion", "hit", "powerup", "gameover" };
        private static bool ready;
        private static SoundPlayer musicPlayer;
        public static bool Muted;

        public static void Init()
        {
            try
            {
                foreach (string n in Names) Open(n, n);
                musicPlayer = new SoundPlayer(Path.Combine(AppContext.BaseDirectory, "Assets", "Sounds", "music.wav"));
                musicPlayer.LoadAsync();
                ready = true;
            }
            catch { ready = false; }
        }

        private static void Open(string alias, string file)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Assets", "Sounds", file + ".wav");
            mciSendString("open \"" + path + "\" type waveaudio alias " + alias, null, 0, IntPtr.Zero);
        }

        public static void Play(string alias)
        {
            if (!ready || Muted) return;
            try
            {
                mciSendString("seek " + alias + " to start", null, 0, IntPtr.Zero);
                mciSendString("play " + alias, null, 0, IntPtr.Zero);
            }
            catch { }
        }

        public static void StartMusic()
        {
            if (!ready || Muted) return;
            try
            {
                musicPlayer.PlayLooping();
            }
            catch { }
        }

        public static void StopMusic()
        {
            if (!ready) return;
            try { musicPlayer.Stop(); } catch { }
        }

        public static void ToggleMute()
        {
            Muted = !Muted;
            if (Muted) StopMusic(); else StartMusic();
        }

        public static void Shutdown()
        {
            if (!ready) return;
            try { mciSendString("close all", null, 0, IntPtr.Zero); } catch { }
        }
    }
}
