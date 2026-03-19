using UnityEngine;

namespace KMJ._02.Scripts.Goods
{
    [CreateAssetMenu(fileName = "Goods", menuName = "Goods", order = 0)]
    public class GoodsSO : ScriptableObject
    {
        [Header("GOODS NAME")] 
        [field: SerializeField]
        public string goodsName;

        [Header("GOODSAMOUNT")] 
        [Range(0, 99999999)]
        [Space(10)] 
        public int goodsAmount;
    }
}