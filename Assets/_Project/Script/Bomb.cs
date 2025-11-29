using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    [SerializeField] int damage;
    LifeController lifeController;

    void OnTriggerEnter2D(Collider2D other)
    {
        lifeController = other.GetComponent<LifeController>();

        if (lifeController != null)
        {
            lifeController.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
