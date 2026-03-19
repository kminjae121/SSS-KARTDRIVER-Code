using UnityEngine;

public abstract class PassiveCard : MonoBehaviour
{
    [Header("CardSO")] 
    [SerializeField] private CardSO _thisCard;

    private int _CardLevel = 1;

    protected int _passiveCardCount;
    
    private void OnValidate()
    {
        if (_thisCard == null)
            return;
        if (_thisCard.cardType == CardType.Active)
            Debug.LogError("다른 타입의 카드를 집어넣음");
    }
}
