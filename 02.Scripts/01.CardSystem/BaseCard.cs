using UnityEngine;

public class BaseCard : MonoBehaviour
{
    [Header("Rating")] [SerializeField] private RatingType _ratingType;
    
    public virtual void Ability()
    {
        
    }
    
    public virtual void GetCard()
    {
        
    }
    
    public virtual void EventDefault()
    {

    }

    public virtual void CardFeedback()
    {

    }
    
    public virtual void CardUpdate()
    {
        
    }

    public virtual void ValueChange()
    {
        
    }
}
