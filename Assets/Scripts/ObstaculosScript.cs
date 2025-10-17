using UnityEngine;

public class ObstaculosScript : MonoBehaviour
{
    float screenBorder;
    float xOffset = 0.5f;

    private void Awake()
    {
        screenBorder = Camera.main.orthographicSize * Camera.main.aspect;
    }

    private void Update()
    {
        if (transform.position.x < Camera.main.transform.position.x - screenBorder - xOffset)
        {
            Destroy(gameObject);
        }
    }
}
