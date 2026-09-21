using UnityEngine;

public class PointIndicatorAnimation : MonoBehaviour
{  
    private float duration = 0.6f;
    private float timer;
    private Vector3 startScale;

    void Start()
    {
        startScale = transform.localScale * 5f;    
    }

    void Update()
    {
        timer += Time.deltaTime;

        float t = timer / duration;

        transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);

        if (timer >= duration)
        {
            Destroy(gameObject);
        }
    }
}
