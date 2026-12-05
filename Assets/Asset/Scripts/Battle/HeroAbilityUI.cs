
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HeroAbilityUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HeroAbilityManager abilityManager;
    [SerializeField] private BattleManager battleManager;

    [Header("Meter UI")]
    [SerializeField] private Slider meterSlider;
    [SerializeField] private TextMeshProUGUI meterText;

    [Header("Ability Button")]
    [SerializeField] private GameObject useAbilityButton;

    [Header("Ability Selection Popup")]
    [SerializeField] private GameObject abilityChoicePanel;

    private void Start()
    {
        abilityManager.OnMeterChanged += UpdateMeterUI;

        battleManager.OnTurnChanged += UpdateMeterUI;

        UpdateMeterUI();
    }

    private void Awake()
    {
        if (abilityChoicePanel != null)
            abilityChoicePanel.SetActive(false);

        if (useAbilityButton != null)
            useAbilityButton.SetActive(false);
    }

    private void OnDestroy()
    {
        if (abilityManager != null)
            abilityManager.OnMeterChanged -= UpdateMeterUI;

        if (battleManager != null)
            battleManager.OnTurnChanged -= UpdateMeterUI;
    }

    public void UpdateMeterUI()
    {
        if (abilityManager == null)
            return;

        meterSlider.minValue = 0;
        meterSlider.maxValue = abilityManager.maxMeter;

        meterSlider.value = abilityManager.meter;

        float percentage =
            (float)abilityManager.meter / abilityManager.maxMeter;

        meterText.text =
            Mathf.RoundToInt(percentage * 100f) + "%";

        useAbilityButton.SetActive(
            abilityManager.CanUseAbility &&
            battleManager.IsPlayerTurn()
        );
    }
    public void OpenAbilityChoice()
    {
        if (!abilityManager.CanUseAbility ||
            !battleManager.IsPlayerTurn())
            return;

        abilityChoicePanel.SetActive(true);
    }

    public void ChooseHero()
    {
        if (!abilityManager.CanUseAbility)
            return;

        battleManager.UseTheHero();

        abilityChoicePanel.SetActive(false);

        UpdateMeterUI();
    }

    public void ChooseDarkness()
    {
        if (!abilityManager.CanUseAbility)
            return;

        battleManager.UseTheDarkness();

        abilityChoicePanel.SetActive(false);

        UpdateMeterUI();
    }
    
    public void CloseAbilityChoice()
    {
        abilityChoicePanel.SetActive(false);
    }
}
