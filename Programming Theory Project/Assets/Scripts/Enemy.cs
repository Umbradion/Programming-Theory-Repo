using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    MainManager manager;

    [SerializeField] private float damageCooldown = 1.5f;
    private bool canDamage = true;

    private void Start()
    {
        manager = GameObject.Find("MainManager").GetComponent<MainManager>();
    }

    public virtual void Damage()
    {
        PlayerHealth--;
    }

    private int PlayerHealth //Encapsulation
    {
        get => manager ? manager.playerHealth : 0;
        set
        {
            manager.playerHealth = value < 0 ? 0 : value;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (!canDamage) return;

        Damage();
        canDamage = false;
        StartCoroutine(DamageCooldown());
    }

    private IEnumerator DamageCooldown()
    {
        yield return new WaitForSeconds(damageCooldown);
        canDamage = true;
    }
}
