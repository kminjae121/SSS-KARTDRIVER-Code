using UnityEngine;

public class ThrowShedCard : ActiveCard
{
    [Header("ShedPrefab")]
    [SerializeField] private GameObject _shedPrefab;
    
    public override void Ability()
    {
        base.Ability();
        if (CanUseCard(_thisCard.Cardname))
        {
            Instantiate(_shedPrefab,transform.position,Quaternion.identity);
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
