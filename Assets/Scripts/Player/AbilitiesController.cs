using UnityEngine;
using UnityEngine.InputSystem;

public class AbilityController : MonoBehaviour
{
    public AbilityDatabase abilityDatabase; //to testowo tutaj, pozniej przeniesc to do day manager jak zaczniesz go robic
    public AbilityInstance[] abilities = new AbilityInstance[3];
    public AbilityInstance selectedAbility;
    private bool isTargeting;
    public bool IsTargeting => isTargeting;

    public AbilityVisual abilityVisual;

    private AbilityContext context;

    [Header("AbilitiesDisplay")]

    [SerializeField] GameObject AbilitiesDisplay;
    [SerializeField] GameObject AbilityUIDisplayPrefab;
    private AbilityDisplayScript[] abilityDisplays =
    new AbilityDisplayScript[3];

    private void Awake()
    {
        context = new AbilityContext(gameObject);
    }

    void Start()
    {
        EquipAbility(0, abilityDatabase.allAbilities[0]); //rowniez testowo
        EquipAbility(1, abilityDatabase.allAbilities[1]);
        EquipAbility(2, abilityDatabase.allAbilities[2]);
    }

    public void EquipAbility(int index, AbilityData data)
    {
        abilities[index] = new AbilityInstance(data);

        GameObject abilityDisplayPrefab = Instantiate(AbilityUIDisplayPrefab,AbilitiesDisplay.transform.position,Quaternion.identity,AbilitiesDisplay.transform);
        AbilityDisplayScript display =
        abilityDisplayPrefab.GetComponent<AbilityDisplayScript>();
        abilityDisplays[index] = display;

        display.SetIconAndKey(data.icon, index + 1);
        display.SetCooldownProgress(abilities[index].CooldownProgress);
    }

    public bool TryUpgradeAbility(int index)
    {
        if (index < 0 || index >= abilities.Length)
            return false;

        AbilityInstance ability = abilities[index];
        if (ability == null)
            return false;

        return ability.LevelUp();
    }

    public bool TryApplyUpgrade(int abilityIndex, AbilityModifierType modifierType, float value)
    {
        if (abilityIndex < 0 || abilityIndex >= abilities.Length)
            return false;

        AbilityInstance ability = abilities[abilityIndex];
        if (ability == null)
            return false;

        ability.AddModifier(modifierType, value);
        return true;
    }

    public void ResetAbilities()
    {
        foreach (var ability in abilities)
        {
            if (ability != null)
                ability.ResetLevel();
        }
    }

    public bool TryActivateSelected(Vector2 targetPosition)
    {
        if (selectedAbility == null)
            return false;

        if (abilityVisual == null)
            return false;

        bool activated = selectedAbility.TryActivate(
            context,
            targetPosition,
            abilityVisual.gameObject);

        if (activated)
            UnselectAbility();

        return activated;
    }

    public void SelectAbility(int index)
    {
        if (index < 0 || index >= abilities.Length)
            return;

        selectedAbility = abilities[index];
        if (selectedAbility == null)
            return;

        if (!selectedAbility.IsReady)
        {
            selectedAbility = null;
            Debug.Log($"Ability \"{abilities[index].Data.abilityName}\" is on cooldown.");
            return;
        }

        InstantianeVisuals(selectedAbility);

        if(selectedAbility != null)
        {
            if(selectedAbility.Data.targetingType != TargetingType.Instant)
            {
                abilityVisual.ShowRange(selectedAbility.CurrentStats.range, selectedAbility.Data.targetingType);
                Debug.Log("I am targeting");
                isTargeting = true;
            }
            else
            {
                isTargeting = false;
                TryActivateSelected(Vector2.zero);
            }
        }
    }

    public void UnselectAbility()
    {
        selectedAbility = null;
        Destroy(abilityVisual.gameObject);
        isTargeting = false;
    }

    void Update()
    {
        for (int i = 0; i < abilities.Length; i++)
        {
            if (abilities[i] == null || abilityDisplays[i] == null)
                continue;

            abilityDisplays[i].SetCooldownProgress(
                abilities[i].CooldownProgress);
        }
        
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            if(selectedAbility != null && abilityVisual != null)
            {
                UnselectAbility();
                return;
            }
            SelectAbility(0);
        }
        else if(Input.GetKeyDown(KeyCode.Alpha2))
        {
            if(selectedAbility != null && abilityVisual != null)
            {
                UnselectAbility();
                return;
            }
            SelectAbility(1);
        }
        else if(Input.GetKeyDown(KeyCode.Alpha3))
        {
            if(selectedAbility != null && abilityVisual != null)
            {
                UnselectAbility();
                return;
            }
            SelectAbility(2);
        }
    }

    private void InstantianeVisuals(AbilityInstance ability)
    {
        GameObject visualObject = Instantiate(ability.Data.abilityVisualPrefab, transform.position, Quaternion.identity, transform);
        abilityVisual = visualObject.GetComponent<AbilityVisual>();
    }
}
