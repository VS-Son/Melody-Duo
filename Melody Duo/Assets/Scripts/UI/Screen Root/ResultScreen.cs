using System.Globalization;
using TMPro;
using UI.Base;
using UI.Core;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Screen_Root
{
    public class ResultScreen : UIScreen
    {
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private GameObject newRecord;
        [SerializeField] private TMP_Text perfectText;
        [SerializeField] private TMP_Text greatText;
        [SerializeField] private TMP_Text goodText;
        [SerializeField] private TMP_Text missText;
        [SerializeField] private Button homeButton;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button nextButton;

        private void Awake()
        {
            ScreenButton.Bind(homeButton, UIScreenType.HomeScreen);
            ScreenButton.Bind(retryButton, UIScreenType.GameplayScreen);
            ScreenButton.Bind(nextButton, UIScreenType.ActionPhaseScreen);
        }

        /// <summary>Fill the screen with the result of the song just played.</summary>
        public void SetResult(int score, int perfect, int great, int good, int miss, bool isNewRecord)
        {
            SetNumber(scoreText, score);
            SetNumber(perfectText, perfect);
            SetNumber(greatText, great);
            SetNumber(goodText, good);
            SetNumber(missText, miss);
            if (newRecord != null) newRecord.SetActive(isNewRecord);
        }

        private static void SetNumber(TMP_Text text, int value)
        {
            if (text != null) text.text = value.ToString("N0", CultureInfo.InvariantCulture);
        }
    }
}
