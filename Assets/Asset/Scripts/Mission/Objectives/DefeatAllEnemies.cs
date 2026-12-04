using System.Collections.Generic;
using UnityEngine;

public class DefeatAllEnemies: MissionObjective
{
    public DefeatAllEnemies(List<Unit> allEnemies)
    {
        List<Unit> listOfEnemies = allEnemies;
    }

    public MissionObjectiveType ObjectiveType;

    public string Description;

    public string TargetUnitID;

    public Vector2Int TargetTile;

    public int RequiredTurns;

    public bool IsCompleted;

}
