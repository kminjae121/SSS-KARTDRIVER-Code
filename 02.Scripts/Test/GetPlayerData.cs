using System;
using System.Threading.Tasks;
using HN.Code.References;
using KMJ._02.Scripts.FirebaseCompo;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class GetPlayerData : MonoSingleton<GetPlayerData>
{
    private FirebaseManager _fireBaseManager;
    
    protected override void Awake()
    {
        DontDestroyOnLoad(gameObject);
        
        _fireBaseManager = new FirebaseManager();
        
        _fireBaseManager.Initialize(async () =>
        {
            _fireBaseManager.GetAllDataFromFirebase();
            await Awaitable.WaitForSecondsAsync(Random.Range(9, 15));
            SceneManager.LoadScene(SceneNames.Lobby);
        });
    }

    public async void SaveData(Data data)
    {
        await _fireBaseManager.Initialize(() =>
        {
             _fireBaseManager.SaveDataSingle(data); 
        });
    }

    public async Task<Data> GetDataForName(string ID, Action<Data> onComplete = null)
    {
        await _fireBaseManager.Initialize();

        Data data = new Data();
        
        await _fireBaseManager.ReadAllUserData(ID,datas =>
        {
            data = datas;
        });
        
        if (!_fireBaseManager.allUserData.dataList.Contains(data))
        {
            _fireBaseManager.allUserData.dataList.Add(data);
            SaveData(data);
        }

        onComplete?.Invoke(data);
        
        return data; 
    }

    public async Task<Data> GetDataSelf(Action<Data> onComplete = null)
    {
        return await GetDataForName(SystemInfo.deviceUniqueIdentifier, onComplete);
    }
}
