using System;
using System.Collections;
using UnityEngine;

public class MassCard : ActiveCard
{
   private Rigidbody _rbCompo;
   
   public override void Ability()
   {
      base.Ability();
      if (CanUseCard(_thisCard.Cardname))
      {
         StartCoroutine(Armor());
      }
      else
         return;
      
   }

   public override void CardFeedback()
   {
      base.CardFeedback();
   }

   public override void GetCard()
   {
      base.GetCard();
   }

   public override void ValueChange()
   {
      base.ValueChange();
   }

   public override void EventDefault()
   {
      base.EventDefault();
   }

   private void Update()
   {
      
   }

   private IEnumerator Armor()
   {
      _rbCompo.mass = 999f;
      _rbCompo.angularDamping = 0f;
      _rbCompo.constraints = RigidbodyConstraints.FreezeRotation;
      yield return new WaitForSeconds(maxCoolTime);
      _rbCompo.mass = 999f;
      _rbCompo.mass = 1f;
      _rbCompo.angularDamping = 0.05f;
      _rbCompo.constraints = RigidbodyConstraints.None;
   }
}
