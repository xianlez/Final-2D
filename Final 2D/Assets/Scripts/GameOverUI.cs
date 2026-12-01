using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;

    public void Activate(int commonCount, int uncommonCount, int rareCount, int finalPoints,
        int completed, int required)
    {
        foreach (TMP_Text label in GetComponentsInChildren<TMP_Text>(true))
        {
            switch (label.name)
            {
                case "Text_FinalCommonPoints":
                    label.text = $"Common: {commonCount}";
                    break;
                case "Text_FinalUncommonPoints":
                    label.text = $"Uncommon: {uncommonCount}";
                    break;
                case "Text_FinalRarePoints":
                    label.text = $"Rare: {rareCount}";
                    break;
                case "Text_FinalScore":
                    label.text = $"Final score: {finalPoints}\nTargets: {completed}/{required}";
                    break;
            }
        }

        gameObject.SetActive(true);
    }

    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}
