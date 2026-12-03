using UnityEngine;
[System.Serializable]
public class MissionObjective
{
    public MissionObjective(MissionObjectiveType ObjectiveType)
    {
        MissionObjectiveType Objective = ObjectiveType;

        string Description = "Complete the objective";

        string TargetUnitID = "12345";

        Vector2Int TargetTile = new Vector2Int(0, 0);

        int RequiredTurns = 0;

        bool IsCompleted = false;
    }
    public MissionObjective(MissionObjectiveType ObjectiveType, string Description, string TargetUnitID, Vector2Int TargetTile, int RequiredTurns)
    {
        MissionObjectiveType Objective = ObjectiveType;

        string desc = Description;

        string targetUnit = TargetUnitID;

        Vector2Int targetSpot = TargetTile;

        int turns = RequiredTurns; 

        bool IsCompleted = false;
    }
}