using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DG.Tweening;
using KMJ._02.Scripts.Goods;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KMJ._02.Scripts._04.BuyItem
{
    public class BuyCarCompo : MonoBehaviour
    {
        [SerializeField] private CurrentPlayerData playerData;
        [SerializeField] private GoodsManager goodsManager;

        [SerializeField] private List<GameObject> _itemPriceField = null;
        [SerializeField] private TextMeshProUGUI _selectCartBtn;
        [SerializeField] private Button _itemSelectBtn = null;

        private Dictionary<string, GameObject> _itemPriceDictionary;

        [SerializeField] private CanvasGroup _warningUI;
        
        private Coroutine _showUICoroutine;
        
        private string _selectCartName;

        public KartSO _selectKartSO {get; set;}
        
        private void Awake()
        {
            _itemPriceDictionary = new Dictionary<string, GameObject>();
            _itemPriceField.ForEach(obj => _itemPriceDictionary.Add(obj.gameObject.name, obj));
          
        }

        private void Start()
        {
            _warningUI.DOFade(0f, 0f);
        }

        public void GetDataInCollection()
        {
            _itemPriceDictionary.Keys.ToList().ForEach(Name =>
            {
                playerData.thisPlayerData.OwnCars.Keys.ToList().ForEach(car =>
                {
                    if (Name == $"Price{car}")
                    {
                        _itemPriceDictionary.GetValueOrDefault(Name).gameObject.SetActive(false);
                    }
                });
            });
        }
        

        public void SetCartBtn(string cartName)
        {
            _selectCartName = cartName;
            
            _selectKartSO = playerData.kartInfo.GetValueOrDefault(_selectCartName);
            
            if (playerData.thisPlayerData.CarType == _selectCartName)
            {
                _selectCartBtn.text = "장착중";
            }
            else if (playerData.thisPlayerData.OwnCars.ContainsKey(cartName))
            {
                _selectCartBtn.text = "장착하기";
            }
            else
            {
                _selectCartBtn.text = "구매하기";
            }
        }

        public void BuyItem()
        {
            if (playerData.thisPlayerData.OwnCars.ContainsKey(_selectCartName))
            {
                playerData.thisPlayerData.CarTypeEnum = playerData.thisPlayerData.findCartType
                    .GetValueOrDefault(_selectCartName);
                playerData.currentKart = _selectKartSO;
                _selectCartBtn.text = "장착중";
            }
            else if (playerData.UsePlayerCoin(_selectKartSO.price))
            {
                playerData.thisPlayerData.OwnCars.Add(_selectCartName, new ColorData(Color.white));
                _itemPriceDictionary.GetValueOrDefault($"Price{_selectCartName}").SetActive(false);
                _selectCartBtn.text = "장착하기";
                playerData.thisPlayerData.CarTypeEnum = playerData.thisPlayerData.findCartType
                    .GetValueOrDefault(_selectCartName);
                playerData.currentKart = _selectKartSO;
            }
            else
            {
                ShowWariningUI();
            }
            playerData.SavePlayerData();
        }

        private async void ShowWariningUI()
        {
            _warningUI.alpha = 1;
            _warningUI.interactable = true;
            _warningUI.blocksRaycasts = true;
            await Awaitable.WaitForSecondsAsync(1f);
            _warningUI.DOFade(0f, 0.25f);
            _warningUI.interactable = false;
            _warningUI.blocksRaycasts = false;
        }
    }
}