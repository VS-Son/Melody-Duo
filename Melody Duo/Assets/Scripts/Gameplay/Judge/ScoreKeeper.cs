using System;

namespace Gameplay.Judge
{
    /// <summary>Score, combo and accuracy of one play. Plain C#: easy to reset (and, later, to restore on revive).</summary>
    public sealed class ScoreKeeper
    {
        public const int PerfectPoints = 100;
        public const int GoodPoints = 50;

        public int Score { get; private set; }
        public int Combo { get; private set; }
        public int BestCombo { get; private set; }
        public int Perfect { get; private set; }
        public int Good { get; private set; }
        public int Miss { get; private set; }

        public event Action Changed;

        /// <summary>0..1: Perfect counts 1, Good 0.5, Miss 0.</summary>
        public float Accuracy
        {
            get
            {
                var judged = Perfect + Good + Miss;
                return judged == 0 ? 0f : (Perfect + Good * 0.5f) / judged;
            }
        }

        /// <summary>Result stars (0-3) from the accuracy. Placeholder rule until the design gives one.</summary>
        public int Stars => Accuracy >= 0.95f ? 3 : Accuracy >= 0.8f ? 2 : Accuracy >= 0.5f ? 1 : 0;

        public void Add(HitGrade grade)
        {
            switch (grade)
            {
                case HitGrade.Perfect: Perfect++; Combo++; Score += PerfectPoints; break;
                case HitGrade.Good: Good++; Combo++; Score += GoodPoints; break;
                default: Miss++; Combo = 0; break;
            }
            if (Combo > BestCombo) BestCombo = Combo;
            Changed?.Invoke();
        }

        /// <summary>Take back a caught note that will be judged again.</summary>
        public void Undo(HitGrade grade)
        {
            if (grade == HitGrade.Perfect)
            {
                Perfect--;
                Score -= PerfectPoints;
            }
            else if (grade == HitGrade.Good)
            {
                Good--;
                Score -= GoodPoints;
            }
            else return;
            if (Combo > 0) Combo--;
            Changed?.Invoke();
        }

        /// <summary>A caught hold was let go early.</summary>
        public void BreakCombo()
        {
            if (Combo == 0) return;
            Combo = 0;
            Changed?.Invoke();
        }

        public void Reset()
        {
            Score = Combo = BestCombo = Perfect = Good = Miss = 0;
            Changed?.Invoke();
        }

        /// <summary>The numbers at one moment, to go back to after a revive (the best combo is a record and is never lost).</summary>
        public readonly struct Snapshot
        {
            public readonly int Score, Combo, Perfect, Good, Miss;

            public Snapshot(ScoreKeeper from)
            {
                Score = from.Score;
                Combo = from.Combo;
                Perfect = from.Perfect;
                Good = from.Good;
                Miss = from.Miss;
            }
        }

        public void Restore(Snapshot s)
        {
            Score = s.Score;
            Combo = s.Combo;
            Perfect = s.Perfect;
            Good = s.Good;
            Miss = s.Miss;
            Changed?.Invoke();
        }
    }
}
