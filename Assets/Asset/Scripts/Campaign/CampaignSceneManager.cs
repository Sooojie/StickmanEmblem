using UnityEngine;
using UnityEngine.SceneManagement;

public class CampaignSceneManager : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string campaignSceneName = "Campaign";

    [SerializeField] private string[] missionSceneNames =
    {
        "Mission1",
        "Mission2",
        "Mission3",
        "Campaign"
    };

    public void LoadMission(int missionIndex)
    {
        SceneManager.LoadScene(missionSceneNames[missionIndex]);
    }

    public void LoadCampaign()
    {
        SceneManager.LoadScene(campaignSceneName);
    }
}
