using UnityEngine;

namespace Gameplay.Notes
{
    /// <summary>Reuses NoteViews instead of Instantiate/Destroy while playing (no garbage, no hitches).</summary>
    public sealed class NotePool : MonoBehaviour
    {
        [SerializeField] private NoteView prefab;
        [SerializeField] private int prewarm = 24;

        // TODO (Bài 5):
        // public NoteView Get()
        // public void Release(NoteView view)
        // public void ReleaseAll()                  // used by rewind (Bài 7)
    }
}
