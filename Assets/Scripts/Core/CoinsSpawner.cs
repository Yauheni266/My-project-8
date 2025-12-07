using UnityEngine;

public class CoinsSpawner : MonoBehaviour
{
    [SerializeField]  private Coin coinPrefab;
    [SerializeField]  private CoinsSetings coinsSettings;
    
    void Start()
    {
        foreach (var coins in coinsSettings.coinsList)
        {
            if (PlayerPrefs.GetInt($"Coin{coins.index}", 1) == 1)
            {
                var coin = Instantiate(coinPrefab, coins.position, coinPrefab.transform.rotation);
                coin.Init(coins.index);
            }
        }
    }
}
