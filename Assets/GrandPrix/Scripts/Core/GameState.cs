using UnityEngine;

namespace GrandPrix
{
    /// <summary>Saved progress. Uses its own "GP." keys, so the original APEX save is never touched.</summary>
    public static class GameState
    {
        const string K = "GP.";
        const int Sessions = 5;

        /// <summary>Signed team, or -1 before the season contract is signed.</summary>
        public static int Team
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(K + "Team", -1), -1, SeasonData.Teams.Length - 1);
            set => Save("Team", value);
        }

        public static bool HasTeam => Team >= 0;

        public static int Round
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(K + "Round", 0), 0, SeasonData.Rounds.Count - 1);
            set => Save("Round", value);
        }

        public static int Tyre
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(K + "Tyre", 1), 0, 2);
            set => Save("Tyre", value);
        }

        /// <summary>How many of the five sessions are finished in this round.</summary>
        public static int Progress(int round) => Mathf.Clamp(PlayerPrefs.GetInt(K + "Progress." + round, 0), 0, Sessions);

        public static int Result(int round, int session) => PlayerPrefs.GetInt(K + "Result." + round + "." + session, 0);

        public static void FinishSession(int round, int position)
        {
            int session = Progress(round);
            if (session >= Sessions) return;
            PlayerPrefs.SetInt(K + "Result." + round + "." + session, position);
            Save("Progress." + round, session + 1);
        }

        /// <summary>You cannot swap teams in the middle of a race weekend.</summary>
        public static bool WeekendInProgress(int round)
        {
            int p = Progress(round);
            return p > 0 && p < Sessions;
        }

        /// <summary>The first round with a half-finished weekend, or -1.</summary>
        public static int OpenWeekend()
        {
            for (int i = 0; i < SeasonData.Rounds.Count; i++) if (WeekendInProgress(i)) return i;
            return -1;
        }

        public static void ResetAll()
        {
            foreach (var key in new[] { "Team", "Round", "Tyre" }) PlayerPrefs.DeleteKey(K + key);
            for (int r = 0; r < SeasonData.Rounds.Count; r++)
            {
                PlayerPrefs.DeleteKey(K + "Progress." + r);
                for (int s = 0; s < Sessions; s++) PlayerPrefs.DeleteKey(K + "Result." + r + "." + s);
            }
            PlayerPrefs.Save();
        }

        static void Save(string key, int value)
        {
            PlayerPrefs.SetInt(K + key, value);
            PlayerPrefs.Save();
        }
    }
}
