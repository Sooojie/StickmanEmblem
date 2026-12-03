using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Objectives/Defeat All Enemies")]
public class DefeatAllEnemiesObjective : MissionObjective
{
    public int totalEnemies;
    public List<Unit> Enemies;
    public bool CheckCompletion(BattleManager battleManager)
    {
        return battleManager.EnemyUnits.Count == 0;
    }
}