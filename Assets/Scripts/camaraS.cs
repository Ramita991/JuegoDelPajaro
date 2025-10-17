using UnityEngine;

public class camaraS : MonoBehaviour
{
    PlayerMOve playerMO;
    [SerializeField] float xOffset;

    private void Awake()
    {
        playerMO = FindAnyObjectByType<PlayerMOve>();
    }

    private void Update()
    {
        Vector2 playerPos = playerMO.GetPosition();
        transform.position = new Vector3(playerPos.x + xOffset, 0, -10);
    }
}
