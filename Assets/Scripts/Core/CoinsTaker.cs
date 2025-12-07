using System;
using UnityEngine;

public class CoinsTaker : MonoBehaviour
{
    public Action OnCoinTake;
    
    private void OnTriggerEnter(Collider other)
 {
  if (other.CompareTag("Coin"))
  {
   int index = other.gameObject.GetComponent<Coin>().Index;
   PlayerPrefs.SetInt($"coin{index}", 0);
   
   Destroy(other.gameObject);
   var curScore = PlayerPrefs.GetInt("Coins", 0);
   PlayerPrefs.SetInt("Coins", curScore + 1);
   OnCoinTake?.Invoke();
  }
 }
}
