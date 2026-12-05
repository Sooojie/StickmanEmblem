using System.Data;
using System.Runtime.InteropServices;
using UnityEngine;
using System.Collections.Generic;
public class CampaignNode : MonoBehaviour
{
    public Vector2Int coordinates;

    public bool beenVisited;

    public CampaignNode(Vector2Int coord)
    {
        coordinates = coord;
        beenVisited = false;
    }

    public void updateNodeStatus(Unit Hero)
    {
        if(Hero.getCurrentLocation() == coordinates)
        {
            beenVisited = true;
        }
    }

    public Vector2Int getNodeCoordinates()
    {
        return coordinates;
    }

   // public List<>
}