using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Code.ETC;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using Firebase.Extensions;
using Newtonsoft.Json;
using Unity.VisualScripting;
using UnityEngine;

namespace KMJ._02.Scripts.FirebaseCompo
{
    public class FirebaseManager 
    {
        public DatabaseReference reference;
        private FirebaseAuth _auth;
        private FirebaseUser _currentUser;
        public DataCollection allUserData = new DataCollection();

        
        public async Task Initialize(System.Action onLoginSuccess = null)
        {
            Debug.Log("Init");
            await FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
            {
                if (task.Result == DependencyStatus.Available)
                {
                    _auth = FirebaseAuth.DefaultInstance;
                    _currentUser = _auth.CurrentUser;

                    string dbUrl = "https://sss-racinggame-default-rtdb.firebaseio.com/";
                    reference = FirebaseDatabase.GetInstance(dbUrl).RootReference;

                    GuestLogin(onLoginSuccess);
                }
                else
                {
                    Debug.LogError("Firebase 초기화 실패: " + task.Result);
                }
            });
        }
        
        public async void SaveDataSingle(Data data)
        {
            if (_currentUser == null)
            {
                Debug.LogError("저장 실패: 로그인된 유저가 없습니다.");
                return;
            }

            string json = JsonConvert.SerializeObject(data, JsonSetting.JsonSettings);

            var userRef = reference.Child("USER")
                .Child(_currentUser.UserId)
                .Child("BaseData")
                .Child("dataList");

            await userRef.GetValueAsync().ContinueWithOnMainThread(async task =>
            {
                if (task.IsFaulted) return;

                DataSnapshot snapshot = task.Result;
                string existingKey = null;

                foreach (var child in snapshot.Children)
                {
                    var existing = JsonConvert.DeserializeObject<Data>(child.GetRawJsonValue(), JsonSetting.JsonSettings);
                    if (existing.UserID == data.UserID)
                    {
                        existingKey = child.Key;
                        break;
                    }
                }

                if (existingKey != null)
                {
                    await userRef.Child(existingKey).SetRawJsonValueAsync(json);
                }
                else
                {
                    await userRef.Push().SetRawJsonValueAsync(json);
                }
            });
        }

        public async void GetAllDataFromFirebase()
        {
            await reference.Child("USER")
                .GetValueAsync().ContinueWithOnMainThread(task =>
                {
                    if (task.IsFaulted)
                    {
                        Debug.LogError("데이터 가져오기 실패: " + task.Exception);
                    }
                    else if (task.IsCompleted)
                    {
                        DataSnapshot snapshot = task.Result;

                        allUserData.dataList.Clear();

                        foreach (DataSnapshot dataSnapshot in snapshot.Children)
                        {
                            string json = dataSnapshot.GetRawJsonValue();
                            Data data = JsonUtility.FromJson<Data>(json);

                            allUserData.dataList.Add(data);
                        }

                        Debug.Log($"총 데이터 개수: {allUserData.dataList.Count}");
                    }
                });
        }

        private async void GuestLogin(System.Action onSuccess = null)
        {
            if (_currentUser != null)
            {
                onSuccess?.Invoke();
                return;
            }

            await _auth.SignInAnonymouslyAsync().ContinueWithOnMainThread(task =>
            {
                if (task.IsCompleted && !task.IsFaulted && !task.IsCanceled)
                {
                    Debug.Log("게스트 로그인 성공");
                    _currentUser = task.Result.User;
                    onSuccess?.Invoke();
                }
                else
                {
                    Debug.LogError($"게스트 로그인 실패: {task.Exception}");
                }
            });
        }

        
        public void ReadData(Action<DataCollection> onComplete = null)
        {
            if (_currentUser == null)
            {
                onComplete?.Invoke(new DataCollection());
                return;
            }

            reference.Child("USER").Child("BaseData").GetValueAsync()
                .ContinueWithOnMainThread(task =>
                {
                    if (task.IsCompleted)
                    {
                        DataSnapshot snapshot = task.Result;

                        DataCollection dataCollection =
                            JsonConvert.DeserializeObject<DataCollection>(snapshot.GetRawJsonValue(),
                                JsonSetting.JsonSettings);

                        foreach (var data in dataCollection.dataList)
                        {
                            Debug.Log(data.UserID);
                        }

                        onComplete?.Invoke(dataCollection);
                    }
                });
        }

        public async void SaveData(string json)
        {
            if (_currentUser == null)
            {
                Debug.LogError("저장 실패: 로그인된 유저가 없습니다.");
                return;
            }

            await reference.Child("USER").Child("BaseData").Child("dataList").SetRawJsonValueAsync(json)
                .ContinueWithOnMainThread(task =>
                {
                    if (task.IsCompleted)
                    {
                        Debug.Log("데이터 저장 성공");
                    }
                    else
                    {
                        Debug.LogError("데이터 저장 실패: " + task.Exception);
                    }
                });
        }


        public async Task ReadAllUserData(string name, Action<Data> onComplete)
        {
            await GetAllUserData(true, allData =>
            {
                Data thisData = null;
                
                foreach (var collection in allData)
                {
                    foreach (var data in collection.dataList)
                    {
                        if (data.UserID == name)
                        {
                            thisData = data;
                        }
                    }
                }

                if (thisData != null)
                {
                    Debug.Log("데이터불러옴");
                    onComplete(thisData);
                }
                else
                {
                    Debug.Log("데이터생성됨");
                    Dictionary<string, ColorData> carDict = new Dictionary<string, ColorData>();

                    carDict.Add("PracticeCart", new ColorData(Color.white));
                    thisData = new Data()
                    {
                        UserID = name, UserName = "",
                        CarTypeEnum = PlayerCartType.PracticeCart,
                        Level = 1,
                        Coin = 0,
                        OwnCars = carDict,
                    };
                    onComplete(thisData);
                } 
            }); 
        }
        public async Task GetAllUserData(bool includeCurrentUser, Action<List<DataCollection>> onComplete = null)
        {
            if (_currentUser == null)
            {
                Debug.LogError("유저가 로그인되지 않았습니다.");
                onComplete?.Invoke(new List<DataCollection>());
                return;
            }

            try
            {
                // USER 전체 가져오기
                DataSnapshot usersSnapshot = await reference.Child("USER").GetValueAsync();

                List<DataCollection> resultList = new List<DataCollection>();

                if (!usersSnapshot.Exists)
                {
                    onComplete?.Invoke(resultList);
                    return;
                }

                foreach (DataSnapshot userSnapshot in usersSnapshot.Children)
                {
                    string userId = userSnapshot.Key;

                    if (!includeCurrentUser && userId == _currentUser.UserId)
                        continue;

                    // BaseData 안의 dataList 가져오기
                    if (!userSnapshot.HasChild("BaseData/dataList"))
                        continue;

                    DataSnapshot dataListSnap = userSnapshot.Child("BaseData").Child("dataList");

                    DataCollection collection = new DataCollection();

                    foreach (DataSnapshot dataSnap in dataListSnap.Children)
                    {
                        try
                        {
                            string rawJson = dataSnap.GetRawJsonValue();
                            if (string.IsNullOrEmpty(rawJson))
                                continue;

                            Data data = JsonConvert.DeserializeObject<Data>(rawJson, JsonSetting.JsonSettings);
                            if (data != null)
                                collection.dataList.Add(data);
                        }
                        catch (Exception ex)
                        {
                            Debug.LogError($"데이터 파싱 실패 ({userId}): {ex}");
                        }
                    }

                    resultList.Add(collection);
                }

                onComplete?.Invoke(resultList);
            }
            catch (Exception ex)
            {
                Debug.LogError($"전체 유저 데이터 로딩 실패: {ex}");
                onComplete?.Invoke(new List<DataCollection>());
            }
        }
    }
}