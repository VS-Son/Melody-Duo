using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Notes
{
    /// <summary>Reuses NoteViews instead of Instantiate/Destroy while playing (no garbage, no hitches).</summary>
    public sealed class NotePool : MonoBehaviour
    {
        [SerializeField] private NoteView prefab;
        [Tooltip("Created when the root is set, so the first notes of a song cost nothing.")]
        [SerializeField] private int prewarm = 24;

        private readonly Stack<NoteView> _free = new();
        private Transform _root;

        /// <summary>Where the notes live (under the gameplay world, so they hide with it).</summary>
        public void SetRoot(Transform root)
        {
            if (_root == root) return;
            _root = root;
            foreach (var view in _free) view.transform.SetParent(root, false);
            while (_free.Count < prewarm) Release(Instantiate(prefab, root));
        }

        public NoteView Get()
        {
            var view = _free.Count > 0 ? _free.Pop() : Instantiate(prefab, _root);
            view.gameObject.SetActive(true);
            return view;
        }

        public void Release(NoteView view)
        {
            view.gameObject.SetActive(false);
            _free.Push(view);
        }
    }
}
