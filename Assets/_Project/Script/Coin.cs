using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    int coins;
    CoinsHandler checkCoins;

    void OnTriggerEnter2D(Collider2D other)
    {
        coins++;
        checkCoins = other.GetComponent<CoinsHandler>();
        if (checkCoins != null)
        {
            checkCoins.AddCoins(coins);
            Destroy(gameObject);
        }
    }
}
