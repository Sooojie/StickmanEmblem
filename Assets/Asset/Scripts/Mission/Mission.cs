using System.Collections.Generic;
using UnityEngine;

public class Mission: MonoBehaviour
{
public string MissionID;
public string MissionName;

public string StoryDescription;

public string BattlefieldMap;

public List<Vector2Int> PlayerDeploymentPositions;
public List<Vector2Int> EnemyDeploymentPositions;

public List<Unit> AvailablePlayerUnits;
public List<Unit> EnemyUnits;

public int StartingGold;

public List<MissionObjective> Objectives;

public MissionReward Rewards;

public List<string> StoryEvents;
}