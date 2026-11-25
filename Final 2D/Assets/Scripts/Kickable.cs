using UnityEngine;

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    private bool _wasKicked;
    private GameController _gameController;

    private void Start()
    {
        _gameController = FindFirstObjectByType<GameController>();
    }

    public void Kick(Vector3 force)
    {
        if (_wasKicked)
            return;

        _wasKicked = true;
        _rigidbody.AddForce(force, ForceMode2D.Impulse);
        _gameController.Kicked(gameObject);
    }
}
