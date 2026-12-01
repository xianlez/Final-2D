using UnityEngine;

public class TimedDestroy : MonoBehaviour
{
    public void Begin(float duration)
    {
        Destroy(gameObject, duration);
    }
}
