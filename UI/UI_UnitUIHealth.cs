using System.Diagnostics;
using UnityEngine;

public class UI_UnitUIHealth : ComponentLoader
{
    public enum UIUnitTarget
    {
        health, mana, exp
    }
    public UIUnitTarget target;
    public Gradient gradient;
    public override void PassObject(object obj)
    {
        if (!image) return;
        if (obj is Hero hero)
        {
            float p = GetTarget(hero);
            image.fillAmount = p;
            image.color = gradient.Evaluate(p);
            gameObject.SetActive(true);
        }
        else
        {
            image.fillAmount = 0;
            gameObject.SetActive(false);
        }

    }

    private float GetTarget(Hero hero)
    {
        switch (target)
        {
            default: return hero.health.HealthPercent;
            case UIUnitTarget.mana: return hero.health.ManaPercent;
            case UIUnitTarget.exp: return hero.experience / hero.nextLevelRequirement; 
        }
    }
}
