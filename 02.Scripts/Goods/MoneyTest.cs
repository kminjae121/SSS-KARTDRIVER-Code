using System;
using TMPro;
using UnityEngine;

namespace KMJ._02.Scripts.Goods
{
    public class MoneyTest : MonoBehaviour
    {
        [SerializeField] private CurrentPlayerData _thisPlayerData;

        [SerializeField] private TextMeshProUGUI _moneyTxt;

        private void Update()
        {
            _moneyTxt.text = $"$ {_thisPlayerData.thisPlayerData.Coin.ToString("N0")}";
        }
    }
}