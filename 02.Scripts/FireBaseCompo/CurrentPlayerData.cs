using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using KMJ._02.Scripts._04.BuyItem;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CurrentPlayerData : MonoBehaviour
{
    public event Action OnDataLoaded;
    
    public Data thisPlayerData = null;

    private string deviceId => SystemInfo.deviceUniqueIdentifier;

    [SerializeField] private BuyCarCompo _buyCarCompo = null;

    [field: SerializeField] public KartSO currentKart { get; set; }
    
    public Dictionary<string,KartSO> kartInfo = new Dictionary<string, KartSO>();
    
    [SerializeField] private List<KartSO> kartList = new List<KartSO>();
    private async void Start()
    {
        kartList.ForEach(name => kartInfo.Add(name.name,name));

        if (SceneManager.GetActiveScene().name != "SHLobby")
        {
            SetPlayerData();
        }
    }

    private void Update()
    {
    }

    public void SetPlayerName(string name)
    {
        if (name == "")
        {
            thisPlayerData.UserName = thisPlayerData.UserName;
        }
        else if (thisPlayerData != null)
        {
            thisPlayerData.UserName = name;
        }   
    }

    public void GetPlayerCoin(int amount)
    {
        thisPlayerData.Coin += amount;
        
        SavePlayerData();
    }

    public bool UsePlayerCoin(int modifierValue)
    {
        if (thisPlayerData.Coin - modifierValue < 0)
        {
            return false;
        }

        thisPlayerData.Coin -= modifierValue;
        
        SavePlayerData();
        return true;
    }

    public void LevelUp(int amount)
    {
        thisPlayerData.currentLevelUpAmount += amount;
        
        if (thisPlayerData.NeedlevelUpAmount <= thisPlayerData.currentLevelUpAmount)
        {
            thisPlayerData.Level += 1;
        }
        SavePlayerData();
    }
    
    public async Task SetPlayerData(string playerName = "")
    {
        thisPlayerData = await GetPlayerData.Instance.GetDataForName(deviceId);
        
        SetPlayerName(playerName);
        
         
         Dictionary<string , PlayerCartType> playerCartType = new Dictionary<string , PlayerCartType>();
                   
         foreach (PlayerCartType cart in Enum.GetValues(typeof(PlayerCartType)))
         {
             string cartName = cart.ToString(); 
             if (!playerCartType.ContainsKey(cartName)) 
             {
                 playerCartType.Add(cartName, cart);
             }
         }

         if (!thisPlayerData.OwnCars.ContainsKey("PracticeCart"))
         {
             thisPlayerData.OwnCars.Add("PracticeCart",new ColorData(Color.white));
         }

         thisPlayerData.findCartType = playerCartType;

         if (_buyCarCompo != null)
         {
             _buyCarCompo.GetDataInCollection();
         }

         currentKart = kartInfo.GetValueOrDefault(thisPlayerData.CarTypeEnum.ToString());
         
         OnDataLoaded?.Invoke();
    }

    public void SavePlayerData()
    {
        Debug.Log("저장됨");
        GetPlayerData.Instance.SaveData(thisPlayerData);
    }

    public Data GivePlayerData()
    {
        return thisPlayerData;
    }
}
