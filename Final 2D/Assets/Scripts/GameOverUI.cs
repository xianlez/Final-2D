using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to the Text Components for the
    //      various points texts.

    public void ShowChecklistResult(int completed, int required)
    {
        foreach (TMP_Text label in GetComponentsInChildren<TMP_Text>(true))
        {
            if (label.name == "Text_FinalScore")
                label.text = $"Targets: {completed}/{required}";
            else if (label.name.StartsWith("Text_Final") || label.name.EndsWith("Multiplier"))
                label.gameObject.SetActive(false);
        }

        gameObject.SetActive(true);
    }

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        gameObject.SetActive(true);

        // Update the points text with the final scores.
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   
