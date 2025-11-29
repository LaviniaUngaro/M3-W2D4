using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeController : MonoBehaviour
{
    [SerializeField] int health;

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Debug.Log("Il giocatore è stato sconfitto");
            Destroy(gameObject);
        }
        else
        {
            Debug.Log($"La vita del giocatore è {health}");
        }
    }

    public void TakeHeal(int amount)
    {
        health += amount;
        if (health <= 0)
        {
            Debug.Log("Il giocatore è stato sconfitto");
            Destroy(gameObject);
        }
        else
        {
            Debug.Log($"La vita del giocatore è {health}");
        }
    }
}
