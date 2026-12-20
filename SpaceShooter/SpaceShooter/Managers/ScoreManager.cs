using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SpaceShooter.Managers
{
    public class ScoreEntry
    {
        public string Name;
        public int Score;
        public int Level;
        public string Date;
    }

    /// <summary>Stores the top 10 scores in a text file (file handling).</summary>
    public static class ScoreManager
    {
        private static string FilePath
        {
            get
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SpaceShooter");
                Directory.CreateDirectory(dir);
                return Path.Combine(dir, "scores.txt");
            }
        }

        public static List<ScoreEntry> Load()
        {
            var list = new List<ScoreEntry>();
            try
            {
                if (!File.Exists(FilePath)) return list;
                foreach (string line in File.ReadAllLines(FilePath))
                {
                    string[] p = line.Split('|');
                    if (p.Length < 4) continue;
                    int s, l;
                    if (!int.TryParse(p[1], out s) || !int.TryParse(p[2], out l)) continue;
                    list.Add(new ScoreEntry { Name = p[0], Score = s, Level = l, Date = p[3] });
                }
            }
            catch { }
            return list.OrderByDescending(e => e.Score).Take(10).ToList();
        }

        public static int HighScore()
        {
            var l = Load();
            return l.Count == 0 ? 0 : l[0].Score;
        }

        /// <summary>Adds a score and returns its rank (1-based) or 0 if it did not reach the top 10.</summary>
        public static int Add(string name, int score, int level)
        {
            var list = Load();
            var entry = new ScoreEntry { Name = name.Replace("|", ""), Score = score, Level = level, Date = DateTime.Now.ToString("dd/MM/yyyy") };
            list.Add(entry);
            list = list.OrderByDescending(e => e.Score).Take(10).ToList();
            try
            {
                File.WriteAllLines(FilePath, list.Select(e => e.Name + "|" + e.Score + "|" + e.Level + "|" + e.Date));
            }
            catch { }
            int idx = list.IndexOf(entry);
            return idx < 0 ? 0 : idx + 1;
        }
    }
}
