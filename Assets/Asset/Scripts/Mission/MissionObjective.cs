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
    public MissionObjective(MissionObjectiveType objective)
    {
        MissionObjectiveType ObjectiveType = objective;

        string Description = "Complete the objective";

        string TargetUnitID = "12345";

        Vector2Int TargetTile = new Vector2Int(0, 0);

        int RequiredTurns = 0;

        bool IsCompleted = false;
    }
    public MissionObjective(MissionObjectiveType objective, string desc, string targetUnit, Vector2Int targetSpot, int turns)
    {
        MissionObjectiveType ObjectiveType = objective;

        string Description = desc;

        string TargetUnitID = targetUnit;

        Vector2Int TargetTile = targetSpot;

        int RequiredTurns = turns; 

        bool IsCompleted = false;
    }

    public void setDescription(string Description)
    {
        string desc = Description;
    }

    public void setDescription(string Description)
    {
        string desc = Description;
    }


}