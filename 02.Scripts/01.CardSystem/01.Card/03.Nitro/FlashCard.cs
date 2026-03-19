using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FlashCard : ActiveCard
{
    [Header("Flash Obj")]
    [SerializeField] private GameObject _flashCardPrefab;
    
    public override void Ability()
    {
        base.Ability();
        StartCoroutine(Flash());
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

    private IEnumerator Flash()
    {
        _flashCardPrefab.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        _flashCardPrefab.SetActive(false);
    }
}
