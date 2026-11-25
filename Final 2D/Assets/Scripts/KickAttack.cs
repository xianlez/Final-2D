using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 0.15f;
    [SerializeField] private Vector3 _kickAmount = Vector3.up;

    private float _remaining;

    private void OnEnable()
    {
        _remaining = _lifetime;
    }

    private void FixedUpdate()
    {
        _remaining -= Time.fixedDeltaTime;
        if (_remaining <= 0f)
            gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Kickable item))
            item.Kick(_kickAmount);
    }
}
