using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Heal : MonoBehaviour
{
    [SerializeField] int healAmount;
    LifeController lifeController;

    void OnTriggerEnter2D(Collider2D other)
    {
        lifeController = other.GetComponent<LifeController>();
        if (lifeController != null)
        {
            lifeController.TakeHeal(healAmount);
            Destroy(gameObject);
        }
    }
}
