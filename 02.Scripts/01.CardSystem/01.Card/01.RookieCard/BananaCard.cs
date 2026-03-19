using UnityEngine;

public class BananaCard : ActiveCard
{
    [Header("BananaPrefabs")]
    [SerializeField] private GameObject _bananaPrefab;

    public override void Ability()
    {
        base.Ability();
        if (CanUseCard(_thisCard.Cardname))
        {
            Instantiate(_bananaPrefab,transform.position, Quaternion.identity);
            CurrentTimeClear(_thisCard.Cardname);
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
