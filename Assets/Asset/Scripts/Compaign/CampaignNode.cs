using System.Collections.Generic;

public class CampaignNode
{
    public string NodeID;
    public CampaignNodeType NodeType;

    public bool isUnlocked;
    public bool isCompleted;

    public string getNode(string nodeID)
    {
        return NodeID;
    }
    public List<string> ConnectedNodes = new();
}