using UnityEngine;

public class MisailCard : ActiveCard
{
    [SerializeField] private GameObject _miailPrefab;
    public override void Ability()
    {
        base.Ability();
        if (CanUseCard(_thisCard.Cardname))
        {
            Instantiate(_miailPrefab,transform.position,Quaternion.identity);
        }
        else
            return;
    }

    public override void CardUpdate()
    {
        base.CardUpdate();
    }

    public override void CardFeedback()
    {
        base.CardFeedback();
    }

    public override void EventDefault()
    {
        base.EventDefault();
    }

    public override void GetCard()
    {
        base.GetCard();
    }

    public override void ValueChange()
    {
        base.ValueChange();
    }
}
