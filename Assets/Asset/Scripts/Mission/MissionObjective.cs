using UnityEngine;
[System.Serializable]
public class MissionObjective: MonoBehaviour
{
       // public MissionObjectiveType ObjectiveType;

        public string Description;

        public int RequiredTurns; 

        public bool IsCompleted;

    public MissionObjective(string desc, int turns)
    {
       // MissionObjectiveType ObjectiveType = objective;

        string Description = desc;

        int RequiredTurns = turns; 

        bool IsCompleted = false;
    }

    public void setDescription(string desc)
    {
        Description = desc;
    }

    public string getDescription()
    {
        return Description;
    }

        public void setTurns(int turns)
    {
        RequiredTurns = turns;
    }

    public int getRequiredTurns()
    {
        return RequiredTurns;
    }

    public bool missionStatus()
    {
        return IsCompleted;
    }


}
/*
using UnityEngine;
[System.Serializable]
public class MissionObjective: MonoBehaviour
{
       // public MissionObjectiveType ObjectiveType;

        public string Description;

        public string TargetUnitID;

        public Vector2Int TargetTile;

        public int RequiredTurns; 

        public bool IsCompleted;
    public MissionObjective()
    {
      //  MissionObjectiveType ObjectiveType = objective;

        string Description = "Complete the objective";

        string TargetUnitID = "12345";

        Vector2Int TargetTile = new Vector2Int(0, 0);

        int RequiredTurns = 0;

        bool IsCompleted = false;
    }
    public MissionObjective(string desc, string targetUnit, Vector2Int targetSpot, int turns)
    {
       // MissionObjectiveType ObjectiveType = objective;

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

    public string getDescription(string Description)
    {
        return Description;
    }


}
*/