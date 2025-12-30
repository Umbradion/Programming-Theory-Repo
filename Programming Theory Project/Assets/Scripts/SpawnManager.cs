using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject playerPrefab;
    public Vector3 spawnPosition = new Vector3(0f, 2.2f, 1.5f);
    private GameObject player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        if (player == null && playerPrefab != null)
        {
            player = Instantiate(playerPrefab, spawnPosition, playerPrefab.transform.rotation);
            player.tag = "Player";
        }
    }
}
