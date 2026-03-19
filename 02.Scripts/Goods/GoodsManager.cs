using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace KMJ._02.Scripts.Goods
{
    public class GoodsManager : MonoBehaviour
    {
        private Dictionary<string, GoodsSO> goodsInfo = new Dictionary<string, GoodsSO>();

        [SerializeField] private List<GoodsSO> goodsList = new List<GoodsSO>();

        [SerializeField] private CurrentPlayerData _thisPlayerData;
        
        private void Awake()
        {
            goodsList.ForEach(goods =>
            {
                goodsInfo.Add(goods.goodsName, goods);
            });
        }

        public void GetGoods(int modifierValue,string goodsName)
        {
            goodsInfo.GetValueOrDefault(goodsName).goodsAmount += modifierValue;
        }

        public GoodsSO GetGoodsInfo(string gooodsName)
        {
            return goodsInfo.GetValueOrDefault(gooodsName);
        }

        public bool UseGoods(int modifierValue, string goodsName)
        {
            if (goodsInfo.GetValueOrDefault(goodsName).goodsAmount - modifierValue < 0)
                return false;

            goodsInfo.GetValueOrDefault(goodsName).goodsAmount -= modifierValue;
            return true;
        }
    }
}
