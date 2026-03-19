using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostCard : ActiveCard
{
    private Collider thisCollider;
    
    public override void Ability()
    {
        base.Ability();
        if (CanUseCard(_thisCard.Cardname))
        {
            StartCoroutine(Siren(thisCollider));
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
        thisCollider = GetComponentInChildren<Collider>();
    }
    private IEnumerator Siren(Collider collider)
    {
        collider.isTrigger = true;
        yield return new WaitForSeconds(maxCoolTime);
        collider.isTrigger = false;
    }
    
}
