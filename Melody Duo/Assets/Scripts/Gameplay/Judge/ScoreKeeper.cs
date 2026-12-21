namespace Gameplay.Judge
{
    /// <summary>Score, combo, stars earned in one play. Plain C#: easy to reset on rewind.</summary>
    public sealed class ScoreKeeper
    {
        public int Score { get; private set; }
        public int Combo { get; private set; }
        public int BestCombo { get; private set; }

        // TODO (Bài 6):
        // public void Add(HitGrade grade)
        // public void Reset()
        // public ScoreKeeper Snapshot() / Restore(...)   // rewind (Bài 7) keeps the score from before the mistake
    }
}
