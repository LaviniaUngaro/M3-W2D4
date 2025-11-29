using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinsHandler : MonoBehaviour
{
    [SerializeField] int coinsAmount;

    public void AddCoins(int amount)
    {
        coinsAmount += amount;
        Debug.Log($"Il giocatore ha {coinsAmount} monete");
    }
}
