using UnityEngine;
[System.Serializable]
public class MissionObjective
{
    public MissionObjectiveType ObjectiveType;

    public string Description;

    public string TargetUnitID;

    public Vector2Int TargetTile;

    public int RequiredTurns;

    public bool IsCompleted;
}