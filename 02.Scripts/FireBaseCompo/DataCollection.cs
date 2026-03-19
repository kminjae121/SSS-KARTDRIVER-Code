using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[Serializable]
public class DataCollection
{
    public List<Data> dataList = new List<Data>();
}

[Serializable]  
public class Data
{
    public string UserID;
    public string UserName;
    public float Level;
    public int Coin;

    public float NeedlevelUpAmount = 10;

    public float currentLevelUpAmount;
    //public Image CarImage;
    public PlayerCartType CarTypeEnum;
    public string CarType => CarTypeEnum.ToString();
    
    public Dictionary<string, ColorData> OwnCars = new Dictionary<string, ColorData>();
    
    public Dictionary<string, PlayerCartType> findCartType = new Dictionary<string, PlayerCartType>();
}

[Serializable]
public enum CarType
{
    Basic,
    Normal,
    Hard,
}

[Serializable]
public class ColorData
{
    public float R;
    public float G;
    public float B;
    public float A;

    public ColorData() { }

    public ColorData(Color color)
    {
        R = color.r;
        G = color.g;
        B = color.b;
        A = color.a;
    }

    public Color ToColor()
    {
        return new Color(R, G, B, A);
    }
}