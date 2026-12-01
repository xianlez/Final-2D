using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    [SerializeField] private TMP_Text _timerText;

    private TMP_Text _pointsText;

    private readonly List<ChecklistItemUI> _checklistItems = new();

    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        foreach (GameObject item in items)
        {
            ChecklistItemUI row = Instantiate(_checklistItemPrefab, _checklistParent);
            row.SetItem(item);
            _checklistItems.Add(row);
        }
        
    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        foreach (ChecklistItemUI row in _checklistItems)
        {
            if (row._requiredItem == item)
            {
                row.FoundItem();
                return;
            }
        }
    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        if (_pointsText == null)
        {
            _pointsText = Instantiate(_timerText, transform);
            _pointsText.name = "Rarity Scores";
            _pointsText.rectTransform.anchorMin = new Vector2(0.26f, 0.91f);
            _pointsText.rectTransform.anchorMax = new Vector2(0.84f, 0.99f);
            _pointsText.rectTransform.offsetMin = Vector2.zero;
            _pointsText.rectTransform.offsetMax = Vector2.zero;
            _pointsText.fontSizeMax = 26f;
            _pointsText.enableAutoSizing = true;
            _pointsText.raycastTarget = false;
            _pointsText.alignment = TextAlignmentOptions.Center;
            _pointsText.color = Color.white;
            _pointsText.outlineColor = new Color32(35, 24, 38, 255);
            _pointsText.outlineWidth = 0.24f;
        }

        _pointsText.text = $"Common {commonPoints}  |  Uncommon {uncommonPoints}  |  Rare {rarePoints}";
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        _timerText.text = Mathf.CeilToInt(Mathf.Max(0f, timeLeft)).ToString("00");
    }
}