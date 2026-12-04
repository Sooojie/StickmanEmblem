using UnityEngine;

public class CampaignManager : MonoBehaviour
{
    public Campaign CurrentCampaign;

    public CampaignNode CurrentNode;

    public void CompleteCurrentNode()
    {
        CurrentNode.isCompleted = true;

        foreach(string nodeId in CurrentNode.ConnectedNodes)
        {
            CampaignNode node =
                CurrentCampaign.getNode(nodeId);

            if(node != null)
                node.isUnlocked = true;
        }
    }
}