using System.Collections.Generic;
using UnityEngine;

public class VarigiteCard : ActiveCard
{
    [Header("VarigitePrefab")]
    [SerializeField] private GameObject VarigitePrefab;

    [Header("VirigiteTransform")]
    [SerializeField] private Transform[] varigiteTransform = new Transform[3];
    public override void Ability()
    {
        base.Ability();
        if (CanUseCard(_thisCard.Cardname))
        {
            for (int i = 0; i < 3; i++)
            {
                Instantiate(VarigitePrefab, varigiteTransform[i].position, Quaternion.identity);
            }
        }
        else
            return;
    }
    
    

    public override void CardUpdate()
    {
        base.CardUpdate();
    }

    public override void GetCard()
    {
        base.GetCard();
    }

    public override void CardFeedback()
    {
        base.CardFeedback();
    }

    public override void ValueChange()
    {
        base.ValueChange();
        maxCoolTime -= _modifierValue;
    }

    public override void EventDefault()
    {
        base.EventDefault();
    }
}
