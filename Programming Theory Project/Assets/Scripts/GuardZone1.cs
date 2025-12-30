using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class GuardZone1 : MonoBehaviour
{
    private BoxCollider guardZone1;
    public bool playerInGuardZone1 = false;

    void Awake()
    {
        guardZone1 = GetComponent<BoxCollider>();
        guardZone1.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player has entered Guard Zone 1");
            playerInGuardZone1 = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player has exited Guard Zone 1");
            playerInGuardZone1 = false;
        }
    }
}
