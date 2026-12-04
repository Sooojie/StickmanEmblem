using UnityEngine;

public class CampaignManager : MonoBehaviour
{
    public Campaign CurrentCampaign;

    public CampaignNode CurrentNode;

    public void CompleteCurrentNode()
    {
        CurrentNode.isCompleted = true;

        foreach(string nodeID in CurrentNode.ConnectedNodes)
        {
            string node =
                CurrentCampaign.getNode(nodeID);

        }
    }
}