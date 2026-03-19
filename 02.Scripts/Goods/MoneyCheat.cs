using System;
using UnityEngine;

namespace KMJ._02.Scripts.Goods
{
    public class MoneyCheat : MonoBehaviour
    {
        [SerializeField] private CurrentPlayerData _playerData;


        private void Update()
        {
            if (Input.GetKey(KeyCode.LeftControl)&& Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.G) && Input.GetKey(KeyCode.M))
            {
                _playerData.thisPlayerData.Coin += 999;
            }
        }
    }
}