using System.Collections.Generic;

namespace KMJ._02.Scripts._01.CardSystem._05.Commodities
{
    public class CommoditiesManager : MonoSingleton<CommoditiesManager>
    {
        private Dictionary<string, int> commodities = new Dictionary<string, int>();

        private void Awake()
        {
            commodities.Add("Coin", 0);
        }

        /// <summary>
        /// 특정 재화의 현재 보유량 가져오기
        /// </summary>
        public int GetAmount(string name)
        {
            if (commodities.ContainsKey(name))
                return commodities[name];
            return 0;
        }

        /// <summary>
        /// 특정 재화 추가하기
        /// </summary>
        public void Add(string name, int amount)
        {
            if (amount <= 0) return;

            if (!commodities.ContainsKey(name))
                commodities[name] = 0;

            commodities[name] += amount;
        }

        /// <summary>
        /// 특정 재화 사용하기 
        /// </summary>
        public bool Use(string name, int amount)
        {
            if (amount <= 0) return false;

            if (commodities.ContainsKey(name) && commodities[name] >= amount)
            {
                commodities[name] -= amount;
                return true;
            }

            return false;
        }

        /// <summary>
        /// 모든 재화 초기화 
        /// </summary>
        public void ResetCommodities()
        {
            commodities.Clear();
        }
    }
}