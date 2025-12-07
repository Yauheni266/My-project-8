using UnityEngine;

public class Coin : MonoBehaviour
{
   private int _index;
   public int Index => _index;

   public void Init(int index)
   {
      _index = index;
   }
}
