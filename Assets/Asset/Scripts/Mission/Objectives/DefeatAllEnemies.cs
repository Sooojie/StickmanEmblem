using System.Collections.Generic;
using UnityEngine;

public class DefeatAllEnemies
{
    public List<Unit> allEnemies;

    public MissionObjectiveType ObjectiveType;

    public string Description;

    public string TargetUnitID;

    public Vector2Int TargetTile;

    public int RequiredTurns;

    public bool IsCompleted;

}
