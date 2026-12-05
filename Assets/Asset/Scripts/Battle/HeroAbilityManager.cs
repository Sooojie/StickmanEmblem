
using UnityEngine;
using System;
using System.Collections.Generic;

public enum HeroAbility
{
    None,
    TheHero,
    TheDarkness
}

public class HeroAbilityManager : MonoBehaviour
{
    public BattleManager battleManager;
    public int meter = 0;
    public int maxMeter = 100;

    public bool abilityUsed = false;

    public bool heroActive = false;
    public bool darknessActive = false;

    public int critBonus = 20;

    public event Action OnMeterChanged;

    public bool CanUseAbility =>
    meter >= maxMeter && !abilityUsed;

    public void AddMeter(int damage)
    {
        if (abilityUsed)
            return;

        meter = Mathf.Clamp(meter + damage, 0, maxMeter);

        OnMeterChanged?.Invoke();
    }

    public void ActivateHero(List<UnitController> units)
    {
        if (meter < maxMeter || abilityUsed)
            return;

        abilityUsed = true;
        OnMeterChanged?.Invoke();
        heroActive = true;

        foreach (UnitController controller in units)
        {
            if (controller == null || controller.IsEnemy())
                continue;

            Unit unit = controller.GetComponent<Unit>();

            int healing = Mathf.CeilToInt(
                unit.unitStats.maxHealth * 0.20f
            );

            unit.unitStats.health = Mathf.Min(
                unit.unitStats.health + healing,
                unit.unitStats.maxHealth
            );
        }

        Debug.Log("The Hero activated!");
    }

    public void ActivateDarkness(List<UnitController> units)
    {
        if (meter < maxMeter || abilityUsed)
            return;

        abilityUsed = true;
        OnMeterChanged?.Invoke();
        darknessActive = true;

        foreach (UnitController controller in units)
        {
            // Skip null units and player units
            if (controller == null || !controller.IsEnemy())
                continue;

            Unit unit = controller.GetComponent<Unit>();

            if (unit == null)
                continue;

            int damage = Mathf.CeilToInt(
                unit.unitStats.maxHealth * 0.20f
            );

            battleManager.ApplyAbilityDamage(controller, damage);
        }

        Debug.Log("The Darkness activated!");
    }

    public int GetCritBonus(UnitController attacker)
    {
        if (attacker == null || attacker.IsEnemy())
            return 0;

        if (heroActive || darknessActive)
            return critBonus;

        return 0;
    }

    public void EndHero()
    {
        heroActive = false;
    }

    public void EndDarkness()
    {
        darknessActive = false;
    }

    public void ResetAbility()
    {
        meter = 0;

        abilityUsed = false;

        heroActive = false;
        darknessActive = false;

        OnMeterChanged?.Invoke();
    }
}
