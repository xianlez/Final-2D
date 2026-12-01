using UnityEngine;

public enum ItemRarity { Common, Uncommon, Rare }

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private ItemRarity _rarity;
    [SerializeField] private RuntimeAnimatorController _explosionAnimator;
    [SerializeField] private AudioClip _explosionSound;

    private bool _wasKicked;
    private bool _hasExploded;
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
        _gameController.Kicked(gameObject, _rarity);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!_wasKicked || _hasExploded || collision.collider.GetComponentInParent<Player>())
            return;

        _hasExploded = true;
        var explosion = new GameObject("Bakery Explosion");
        explosion.transform.position = transform.position;
        var sprite = explosion.AddComponent<SpriteRenderer>();
        var itemSprite = GetComponent<SpriteRenderer>();
        sprite.sortingLayerID = itemSprite.sortingLayerID;
        sprite.sortingOrder = itemSprite.sortingOrder + 1;
        explosion.AddComponent<Animator>().runtimeAnimatorController = _explosionAnimator;
        explosion.AddComponent<TimedDestroy>().Begin(_explosionAnimator.animationClips[0].length);
        AudioSource.PlayClipAtPoint(_explosionSound, transform.position);
        Destroy(gameObject);
    }
}
