using UnityEngine;

[CreateAssetMenu (menuName = "CardSO", fileName = "CardSO")]
public class CardSO : ScriptableObject
{
   public string CardCompoName;
   public string Cardname;
   public Sprite _cardImage;
   [Space(10)]
   public CardType cardType = CardType.Passive;

   [Space(10)] 
   public float maxCoolTime;
   public float modifierValue;
   [Space(10)]
   public bool isActive;
}
