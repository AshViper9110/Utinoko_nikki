using System;
using System.Collections;
using AquaGarden.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AquaGarden.Presentation
{
    /// <summary>
    /// 高齢者向けミニゲーム（仮）。シード値から問題を自動生成する。
    /// 同じシードなら同じ問題になる。まちがえても何度でも答え直せる。
    /// </summary>
    public sealed class MiniGameController : MonoBehaviour
    {
        public enum GameType { Calculation, Largest, Change, Sequence, ColorWord, Memory }

        [SerializeField] private GameType gameType;

        [Header("問題")]
        [Tooltip("0なら日付からシードを作る（毎日ちがう問題）")]
        [SerializeField] private int seed;
        [SerializeField, Min(1)] private int questionCount = 5;

        [Header("UI")]
        [SerializeField] private TMP_Text progressText;
        [SerializeField] private TMP_Text questionText;
        [SerializeField] private TMP_Text feedbackText;
        [SerializeField] private Button[] choiceButtons;

        [Header("ログ")]
        [SerializeField] private PlayLogApi playLogApi;

        private System.Random random;
        private int index;
        private int correctChoice;
        private bool waiting;
        private string questionBase;

        private void Start()
        {
            int actualSeed = seed != 0
                ? seed
                : int.Parse(DateTime.UtcNow.AddHours(9).ToString("yyyyMMdd"));
            Debug.Log("[MiniGame] seed=" + actualSeed, this);
            random = new System.Random(actualSeed);
            ShowQuestion();
        }

        private void ShowQuestion()
        {
            progressText.text = (index + 1) + " / " + questionCount;
            feedbackText.text = string.Empty;

            switch (gameType)
            {
                case GameType.Calculation: ShowChoices(MakeCalculation()); break;
                case GameType.Largest: ShowChoices(MakeLargest()); break;
                case GameType.Change: ShowChoices(MakeChange()); break;
                case GameType.Sequence: ShowChoices(MakeSequence()); break;
                case GameType.ColorWord: ShowChoices(MakeColorWord()); break;
                case GameType.Memory: StartCoroutine(ShowMemory()); return;
            }

            waiting = false;
        }

        private void ShowChoices<T>(T[] choices)
        {
            questionBase = questionText.text;
            for (int i = 0; i < choiceButtons.Length; i++)
            {
                choiceButtons[i].GetComponentInChildren<TMP_Text>().text = choices[i].ToString();
                choiceButtons[i].image.color = Color.white;
            }
        }

        // 正解の前後に step きざみの数を並べる（0未満にはしない）
        private int[] MakeAround(int answer, int step)
        {
            int[] choices = new int[choiceButtons.Length];
            correctChoice = Mathf.Min(random.Next(choices.Length), answer / step);
            for (int i = 0; i < choices.Length; i++)
                choices[i] = answer + (i - correctChoice) * step;
            return choices;
        }

        // 種類1: たし算・ひき算
        private int[] MakeCalculation()
        {
            bool add = random.Next(2) == 0;
            int a = random.Next(5, 21);
            int b = random.Next(1, add ? 10 : a);
            int answer = add ? a + b : a - b;
            questionText.text = a + (add ? " ＋ " : " - ") + b + " ＝ ？";
            return MakeAround(answer, 1);
        }

        // 種類2: いちばん大きい数を選ぶ
        private int[] MakeLargest()
        {
            questionText.text = "いちばん大きい数は？";

            int[] choices = new int[choiceButtons.Length];
            correctChoice = 0;
            for (int i = 0; i < choices.Length; i++)
            {
                int value;
                do value = random.Next(1, 100);
                while (Array.IndexOf(choices, value) >= 0);
                choices[i] = value;
                if (value > choices[correctChoice])
                    correctChoice = i;
            }
            return choices;
        }

        // 種類3: おつりの計算
        private int[] MakeChange()
        {
            int paid = random.Next(2) == 0 ? 500 : 1000;
            int price = random.Next(5, paid / 10) * 10;
            questionText.text = paid + "円で " + price + "円の\n買い物。おつりは？";
            return MakeAround(paid - price, 10);
        }

        // 種類4: 数の並び
        private int[] MakeSequence()
        {
            int start = random.Next(1, 11);
            int step = random.Next(2, 6);
            questionText.text = start + "、" + (start + step) + "、" + (start + step * 2) + "、？";
            return MakeAround(start + step * 3, 1);
        }

        // 種類5: 色よみ（言葉ではなく文字の色を答える）
        private string[] MakeColorWord()
        {
            string[] names = { "あか", "あお", "みどり" };
            Color[] colors = { Color.red, Color.blue, new Color(0f, 0.55f, 0f) };

            correctChoice = random.Next(names.Length);
            int word = (correctChoice + random.Next(1, names.Length)) % names.Length;
            questionText.text = "文字の色は？\n<color=#" + ColorUtility.ToHtmlStringRGB(colors[correctChoice])
                + ">" + names[word] + "</color>";
            return names;
        }

        // 種類6: 数字を覚える
        private IEnumerator ShowMemory()
        {
            waiting = true;
            int answer = random.Next(100, 1000);
            SetChoicesVisible(false);
            questionText.text = "おぼえてね\n" + answer;
            yield return new WaitForSeconds(4f);

            // 正解と1けただけちがう数をまぜる
            int[] choices = new int[choiceButtons.Length];
            correctChoice = random.Next(choices.Length);
            choices[correctChoice] = answer;
            for (int i = 0; i < choices.Length; i++)
            {
                if (i == correctChoice)
                    continue;
                int value;
                do
                {
                    int place = random.Next(2) == 0 ? 1 : 10;
                    int digit = answer / place % 10;
                    value = answer + ((digit + random.Next(1, 10)) % 10 - digit) * place;
                }
                while (Array.IndexOf(choices, value) >= 0);
                choices[i] = value;
            }

            questionText.text = "おぼえた数は？";
            ShowChoices(choices);
            SetChoicesVisible(true);
            waiting = false;
        }

        private void SetChoicesVisible(bool visible)
        {
            foreach (Button button in choiceButtons)
                button.gameObject.SetActive(visible);
        }

        public void Answer(int choice)
        {
            if (waiting)
                return;

            string chosen = choiceButtons[choice].GetComponentInChildren<TMP_Text>().text;
            int q = questionBase.LastIndexOf('？');
            if (q >= 0)
                questionText.text = questionBase.Substring(0, q) + chosen + questionBase.Substring(q + 1);

            if (choice != correctChoice)
            {
                feedbackText.text = "あなたの答え： " + chosen + "\n× ちがいます。もういちど！";
                return;
            }

            waiting = true;
            choiceButtons[choice].image.color = new Color(0.4f, 0.85f, 0.4f);
            feedbackText.text = "あなたの答え： " + chosen + "\n○ せいかい！ こたえ： " + chosen;
            StartCoroutine(Next());
        }

        private IEnumerator Next()
        {
            yield return new WaitForSeconds(1.2f);

            if (++index < questionCount)
            {
                ShowQuestion();
                yield break;
            }

            questionText.text = "ぜんぶできました！";
            feedbackText.text = string.Empty;

            // クリアをplay_logsに記録（game_id = GameType順 + 1）
            if (playLogApi == null) playLogApi = FindFirstObjectByType<PlayLogApi>();
            if (playLogApi == null) playLogApi = gameObject.AddComponent<PlayLogApi>();
            playLogApi.Send((int)gameType + 1, questionCount);

            yield return new WaitForSeconds(2f);

            if (DailyCareManager.Instance != null)
                DailyCareManager.Instance.CompleteAndReturn();
            else
                GoMenu();
        }

        public void GoMenu() => SceneManager.LoadScene(MenuSceneController.SceneName);
    }
}
