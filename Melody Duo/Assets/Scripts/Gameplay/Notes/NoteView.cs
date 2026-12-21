using Song.Chart;
using UnityEngine;

namespace Gameplay.Notes
{
    /// <summary>One falling note on screen. Pooled: Bind gives it new data, nothing is destroyed while playing.</summary>
    public sealed class NoteView : MonoBehaviour
    {
        public NoteData Data { get; private set; }

        public void Bind(NoteData data)
        {
            Data = data;
            // TODO (Bài 5): sprite / colour for tap, hold (stretch the body to duration * speed), star
        }

        // TODO (Bài 5): public void SetY(float y)   // called every frame by NoteSpawner
    }
}
