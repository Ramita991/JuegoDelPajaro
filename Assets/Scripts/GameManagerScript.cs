using UnityEngine;

public class GameManagerScript : MonoBehaviour
{
    [SerializeField] GameObject obstaculoPrefab;
    PlayerMOve playerMOven;

    private void Awake()
    {
        InvokeRepeating("SpawnObstaculo", 0f, 1.5f);
        playerMOven = FindAnyObjectByType<PlayerMOve>();
    }

    void SpawnObstaculo()
    {
        Vector2 Playerpos = playerMOven.GetPosition();
        GameObject tmpObstacle = Instantiate(obstaculoPrefab, new Vector2(Playerpos.x + 8, Random.Range(-3f, 3f)), Quaternion.identity);
    }
}
