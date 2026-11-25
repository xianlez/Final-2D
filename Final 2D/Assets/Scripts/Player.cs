using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    private Rigidbody2D _body;
    private SpriteRenderer _sprite;
    private Animator _animator;
    private bool _facingLeft;
    private bool _isGrounded;

    private readonly ContactPoint2D[] _contacts = new ContactPoint2D[8];

    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        _sprite = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _facingLeft = _sprite.flipX;
    }

    private void Update()
    {
        bool left = Input.GetKey(KeyCode.A)
            || Input.GetKey(KeyCode.LeftArrow);
        bool right = Input.GetKey(KeyCode.D)
            || Input.GetKey(KeyCode.RightArrow);
        float direction = (right ? 1f : 0f) - (left ? 1f : 0f);

        if (direction != 0f)
        {
            _facingLeft = direction < 0f;
            _sprite.flipX = _facingLeft;
        }

        Vector2 velocity = _body.linearVelocity;
        velocity.x = direction * _speed;

        _isGrounded = velocity.y <= 0f && HasGroundContact();
        bool jumpPressed = Input.GetKeyDown(KeyCode.W)
            || Input.GetKeyDown(KeyCode.UpArrow);

        if (jumpPressed && _isGrounded)
        {
            velocity.y = _jump;
            _isGrounded = false;
        }

        _body.linearVelocity = velocity;
        _animator.SetBool("Moving", direction != 0f);
        _animator.SetBool("Grounded", _isGrounded);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Kick();
        }
    }

    private void Kick()
    {
        _animator.SetTrigger("Kick");
        GameObject attack = _facingLeft ? _kickLeft : _kickRight;

        if (attack != null)
        {
            attack.SetActive(true);
        }
    }

    private void OnDisable()
    {
        if (_body != null)
        {
            _body.linearVelocity = new Vector2(0f, _body.linearVelocity.y);
        }
    }

    private bool HasGroundContact()
    {
        int count = _body.GetContacts(_contacts);

        for (int i = 0; i < count; i++)
        {
            ContactPoint2D contact = _contacts[i];
            if (contact.normal.y > 0.5f &&
                (contact.collider.CompareTag("Ground") || contact.otherCollider.CompareTag("Ground")))
            {
                return true;
            }
        }

        return false;
    }
}