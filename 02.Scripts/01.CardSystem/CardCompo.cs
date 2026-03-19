using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CardCompo : MonoBehaviour
{
    [SerializeField] private List<CardSO> _skillList;
     
    public Dictionary<string, BaseCard> SkillList;


    private void Start()
    {
        SkillList = new Dictionary<string, BaseCard>();

        if(SkillList == null)
            return;
        else
        {
            foreach (var skillSo in _skillList)
            {
                var type = Type.GetType(skillSo.CardCompoName);

                if (type == null)
                    return;

                var components = gameObject.GetComponentsInChildren(type, true);

                if (components.Length > 0)
                {
                    BaseCard component = components[0] as BaseCard;

                   

                    SkillList.Add(skillSo.Cardname, component);
                }
            }
        }
           

        if (SkillList == null)
            return;
        else
            SkillList.Values.ToList().ForEach(skill => skill.GetCard());
    }
    

    public void AddSkill(CardSO cardSO)
    {
        if (cardSO == null) return;
        _skillList.Add(cardSO);

        var type = Type.GetType(cardSO.CardCompoName);

        var components = gameObject.GetComponentsInChildren(type, true);

        if (components.Length > 0)
        {
            BaseCard component = components[0] as BaseCard;
             
            SkillList.Add(cardSO.name, component);
            SkillList.GetValueOrDefault(cardSO.Cardname).GetCard();
        }

    }


    private void Update()
    {
        if (SkillList == null)
            return;

        SkillList.Values.ToList().ForEach(skill => skill.CardUpdate());
    }


    public void DefaltSkill()
    {
        if (SkillList == null)
            return;

        SkillList.Values.ToList().ForEach(skill => skill.EventDefault());
    }
}
