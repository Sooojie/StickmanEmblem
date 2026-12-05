/*
using System;
using System.Collections.Generic;
using UnityEngine;

public class Campaign : Mission
{
    [Header("Campaign Information")]
    public string CampaignID;
    public string CampaignName;
    public int CurrentMissionIndex;

    [Header("Campaign Missions")]
    public List<Mission> Missions = new();

    public Mission GetCurrentMission()
    {
        if (CurrentMissionIndex < 0 ||
            CurrentMissionIndex >= Missions.Count)
        {
            
            return null;
        }

        return Missions[CurrentMissionIndex];
    }

    public void CompleteMission()
    {
        CurrentMissionIndex++;
    }

    public string getNode(String nodeID)
    {
        return "true";
    }
}
*/