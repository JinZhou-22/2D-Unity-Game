using UnityEngine;

public class HitEffectAutoDestroy : MonoBehaviour
{
    public float lifeTime = 0.5f;

    public float maxScale = 1.6f;
    public float growSpeed = 7f;
    public float shrinkSpeed = 8f;

    private Vector3 initialScale;
    private float timer = 0f;
    private bool isShrinking = false;

    void Start()
    {
        initialScale = transform.localScale;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (!isShrinking)
        {
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                initialScale * maxScale,
                growSpeed * Time.deltaTime
            );

            if (timer > lifeTime * 0.45f)
            {
                isShrinking = true;
            }
        }
        else
        {
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                Vector3.zero,
                shrinkSpeed * Time.deltaTime
            );
        }

        if (timer >= lifeTime)
        {
            Destroy(gameObject);
        }
    }
}