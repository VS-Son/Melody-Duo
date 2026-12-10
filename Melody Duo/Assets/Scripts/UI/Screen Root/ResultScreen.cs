using System.Globalization;
using TMPro;
using UI.Base;
using UI.Core;
using UI.State;
using UnityEngine;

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

        public void OnClickHome() => UIStateMachine.ChangeState(UIScreenType.HomeScreen);

        public void OnClickRetry() => UIStateMachine.ChangeState(UIScreenType.GameplayScreen);

        public void OnClickNext() => UIStateMachine.ChangeState(UIScreenType.ActionPhaseScreen);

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
