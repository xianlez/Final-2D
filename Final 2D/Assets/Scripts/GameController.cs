using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private HUD _hud;
    [SerializeField] private StartGameUI _startGameUI;
    [SerializeField] private GameOverUI _gameOverUI;
    [SerializeField] private Player _player;
    [SerializeField] private float _maxTimeSeconds;
    [SerializeField] private List<GameObject> _requiredItems = new();
    private readonly HashSet<GameObject> _completedItems = new();

    [SerializeField] private AudioClip _music;

    private int _commonCount;
    private int _uncommonCount;
    private int _rareCount;
    private const int UncommonWeight = 2;
    private const int RareWeight = 3;
    private float _timeRemaining;
    private bool _runGame;

    // ------------------------------------------------------------------------
    private void Start()
    {
        SetGameEnabled(false);

        var music = gameObject.AddComponent<AudioSource>();
        music.clip = _music;
        music.loop = true;
        music.volume = 0.35f;
        music.Play();

        RefreshScores();
        _hud.SetRequiredItems(_requiredItems);
        _hud.UpdateTimerText(_maxTimeSeconds);
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void Update()
    {
        if (_runGame)
        {
            _timeRemaining -= Time.deltaTime;
            _hud.UpdateTimerText(_timeRemaining);

            if (_timeRemaining <= 0)
            {
                EndGame();
            }
        }
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void StartGame()
    {
        _startGameUI.gameObject.SetActive(false);
        _gameOverUI.gameObject.SetActive(false);

        SetGameEnabled(true);

        _commonCount = 0;
        _uncommonCount = 0;
        _rareCount = 0;
        RefreshScores();

        _timeRemaining = _maxTimeSeconds;
        _hud.UpdateTimerText(_timeRemaining);
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    // ------------------------------------------------------------------------
    private void EndGame()
    {
        SetGameEnabled(false);

        int finalPoints = _commonCount + UncommonWeight * _uncommonCount + RareWeight * _rareCount;
        _gameOverUI.Activate(_commonCount, _uncommonCount, _rareCount, finalPoints,
            _completedItems.Count, _requiredItems.Count);
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void SetGameEnabled(bool enabled)
    {
        _player.enabled = enabled;
        _runGame = enabled;
    }

    // ------------------------------------------------------------------------
    public void Kicked(GameObject item, ItemRarity rarity)
    {
        if (!_runGame)
            return;

        switch (rarity)
        {
            case ItemRarity.Common:
                _commonCount++;
                break;
            case ItemRarity.Uncommon:
                _uncommonCount++;
                break;
            case ItemRarity.Rare:
                _rareCount++;
                break;
        }

        RefreshScores();
        if (_requiredItems.Contains(item) && _completedItems.Add(item))
            _hud.KickedItem(item);
    }

    private void RefreshScores()
    {
        _hud.UpdatePointsText(_commonCount, _uncommonCount * UncommonWeight, _rareCount * RareWeight);
    }
}
