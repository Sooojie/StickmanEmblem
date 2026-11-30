/*using UnityEngine;
public class CampaignManger: MonoBehavior
{
    public CampaignManger CurrentCampaign;
    public CampaignNode CurrentNode;

    public void CompleteCurrentNode()
    {
        CurrentNode.IsCompleted = true;
        foreach(string nodeID in CurrentNode.ConnectedNodes)
        {
            CampaignNode node = CurrentCampaign.GetNode(nodeID);
            if(node != null)
            {
                node.IsUnlocked = true;
            }
        }
    }

}*/