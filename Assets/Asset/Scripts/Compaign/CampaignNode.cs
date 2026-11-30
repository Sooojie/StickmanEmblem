using System.Collections.Generic;

public class CampaignNode
{
    public string NodeID;
    public CampaignNodeType NodeType;

    public bool isUnlocked;
    public bool isCompleted;
    public List<string> ConnectedNodes = new();
}