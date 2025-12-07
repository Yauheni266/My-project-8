using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CoinsSetings", menuName = "Settings/CoinsSetings")]
public class CoinsSetings : ScriptableObject
{
    public List<Coins> coinsList = new List<Coins>();
     
    
    [Serializable]
    public struct Coins
    {
        public Vector3 position;
        public int index;
    }
}
