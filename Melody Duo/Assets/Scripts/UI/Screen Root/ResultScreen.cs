using System;
using System.Globalization;
using TMPro;
using UI.Base;
using UI.Common_Root;
using UI.Core;
using UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Screen_Root
{
    [Serializable]
    public struct ResultData
    {
        public bool cleared;      // true = "Song Complete!", false = "Try Again!"
        public int stars;         // 0..3
        public int score;
        public int bestScore;     // shown on the fail state
        [Range(0f, 1f)] public float progress; // how far the song got, shown on the fail state
        public int coinReward;    // shown on the win state
        public bool isNewRecord;  // shows the NEW RECORD ribbon on the win state
    }

    public class ResultScreen : UIScreen
    {
        [Header("State")]
        [SerializeField] private Image background;
        [SerializeField] private Sprite winBackground;
        [SerializeField] private Sprite loseBackground;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private string winTitle = "Song Complete!";
        [SerializeField] private string loseTitle = "Try Again!";
        [SerializeField] private Color winTitleColor = new Color32(0xFF, 0xD8, 0x4D, 0xFF);
        [SerializeField] private Color loseTitleColor = Color.white;
        [Tooltip("Objects shown only when the song is cleared.")]
        [SerializeField] private GameObject[] winOnly = Array.Empty<GameObject>();
        [Tooltip("Objects shown only when the song failed.")]
        [SerializeField] private GameObject[] loseOnly = Array.Empty<GameObject>();

        [Header("Stars")]
        [SerializeField] private Image[] stars = Array.Empty<Image>();
        [SerializeField] private Sprite starOn;
        [SerializeField] private Sprite starOff;

        [Header("Values")]
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private GameObject newRecord;
        [SerializeField] private TMP_Text rewardText;
        [SerializeField] private TMP_Text bestScoreText;
        [SerializeField] private RectTransform progressFill;
        [SerializeField] private TMP_Text progressText;

        [Header("Preview (editor only)")]
        [SerializeField] private ResultData preview = new ResultData
        {
            cleared = true, stars = 3, score = 1024580, bestScore = 982340, progress = 0.42f, coinReward = 150, isNewRecord = true
        };

        public void OnClickMoreSong()
        {
            UIStateMachine.ChangeState(UIScreenType.SongsScreen);
            UIManager.GetCommon<TopBarCommon>().home.gameObject.SetActive(true);
            UIManager.GetCommon<TopBarCommon>().back.gameObject.SetActive(false);
        }

        public void OnClickRetry()
        {
            UIStateMachine.ChangeState(UIScreenType.ActionPhaseScreen);
        }

        public void OnClickAllSongs() => UIStateMachine.ChangeState(UIScreenType.SongsScreen);

        public void OnClickHome() => UIStateMachine.ChangeState(UIScreenType.HomeScreen);

        public void Show(ResultData data)
        {
            bool win = data.cleared;
            if (background != null) background.sprite = win ? winBackground : loseBackground;
            if (titleText != null)
            {
                titleText.text = win ? winTitle : loseTitle;
                titleText.color = win ? winTitleColor : loseTitleColor;
            }
            SetActive(winOnly, win);
            SetActive(loseOnly, !win);

            for (int i = 0; i < stars.Length; i++)
            {
                if (stars[i] != null) stars[i].sprite = i < data.stars ? starOn : starOff;
            }

            SetText(scoreText, Format(data.score));
            if (newRecord != null) newRecord.SetActive(win && data.isNewRecord);
            SetText(rewardText, "+" + Format(data.coinReward));
            SetText(bestScoreText, "Best Score: " + Format(data.bestScore));

            float progress = Mathf.Clamp01(data.progress);
            if (progressFill != null) progressFill.anchorMax = new Vector2(progress, progressFill.anchorMax.y);
            SetText(progressText, Mathf.RoundToInt(progress * 100f) + "%");
        }

        [ContextMenu("Preview/Win")]
        private void PreviewWin()
        {
            var d = preview;
            d.cleared = true;
            Show(d);
        }

        [ContextMenu("Preview/Lose")]
        private void PreviewLose()
        {
            var d = preview;
            d.cleared = false;
            d.stars = 1;
            d.score = 248730;
            Show(d);
        }

        private static void SetActive(GameObject[] targets, bool active)
        {
            foreach (var go in targets)
            {
                if (go != null && go.activeSelf != active) go.SetActive(active);
            }
        }

        private static void SetText(TMP_Text text, string value)
        {
            if (text != null) text.text = value;
        }

        private static string Format(int value) => value.ToString("N0", CultureInfo.InvariantCulture);
    }
}
