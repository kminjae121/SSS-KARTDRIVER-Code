using UnityEngine;

public class ThrowBombCard : ActiveCard
{
    [Header("BombPrefab")]
    [SerializeField] private GameObject BombPrefab;
    
    public override void Ability()
    {
        base.Ability();
        if (CanUseCard(_thisCard.Cardname))
        {
            Instantiate(BombPrefab,transform.position,Quaternion.identity);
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
