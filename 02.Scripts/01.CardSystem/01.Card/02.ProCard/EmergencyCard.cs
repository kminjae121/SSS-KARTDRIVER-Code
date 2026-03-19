using System.Collections;
using UnityEngine;

public class EmergencyCard : ActiveCard
{

    [SerializeField] private GameObject _emergencyPoint;
    public override void Ability()
    {
        base.Ability();
        if (CanUseCard(_thisCard.Cardname))
        {
            StartCoroutine(Siren());
        }
        else
            return;
    }

    public override void CardFeedback()
    {
        base.CardFeedback();
    }

    public override void CardUpdate()
    {
        base.CardUpdate();
    }

    public override void EventDefault()
    {
        base.EventDefault();
    }

    public override void GetCard()
    {
        base.GetCard();
    }


    private IEnumerator Siren()
    {
        _emergencyPoint.SetActive(true);
        yield return new WaitForSeconds(maxCoolTime);
        _emergencyPoint.SetActive(false);
    }
}
