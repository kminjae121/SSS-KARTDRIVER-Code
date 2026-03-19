using Unity.VisualScripting;
using UnityEngine;

public class TekaiCard : ActiveCard
{
    [Header("ShieldObjName")]
    [SerializeField] private string _sheldObjName;
  
    
    public override void Ability()
    {
        base.Ability();
        if (CanUseCard(_thisCard.Cardname))
        {
            transform.parent.GetComponentInChildren<SheldCompo>().SheldOn(1);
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
