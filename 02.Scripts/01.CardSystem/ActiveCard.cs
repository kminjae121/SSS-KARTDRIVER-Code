using System;
using UnityEngine;

public abstract class ActiveCard : BaseCard
{
    [Header("CardSO")] 
    [field: SerializeField] public CardSO _thisCard { get; private set; }

    public CardType _thisCardType => _thisCard.cardType;
    
    public float _modifierValue => _thisCard.modifierValue;
    public float maxCoolTime;
    
    public int CardLevel { get; set; } = 1;

    public float currentcoolTime { get; private set; }

    private void OnValidate()
    {
        if (_thisCard == null)
            return;
        
        if(_thisCard.cardType == CardType.Passive)
            Debug.LogError("다른 타입의 카드를 집어넣음");
    }

    private void Awake()
    {
        maxCoolTime = _thisCard.maxCoolTime;
    }


    public override void CardUpdate()
    {
        if(currentcoolTime >= maxCoolTime)
            currentcoolTime = maxCoolTime;


        if (currentcoolTime >= maxCoolTime)
            return;
        else
            currentcoolTime += Time.deltaTime;
        base.CardUpdate();
    }

    public bool CanUseCard(string name)
    {
        if (currentcoolTime >= maxCoolTime)
            return true;
        else
            return false;
    }
    
    public void CurrentTimeClear(string name)
    {
        currentcoolTime = 0;
    }
    
}
