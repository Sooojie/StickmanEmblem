using UnityEngine;

public class Unit : MonoBehaviour
{
    [Header("Unit Information")]
    public string unitName;
    public int gold;

    public Vector2Int currentLocation;

    public UnitStats unitStats;

    [Header("Inventory")]
    public Inventory inventory;
    public Weapon equippedWeapon;

    public Unit(string name, int goldAmount, Vector2Int location, UnitStats stats, Inventory invent, Weapon weapon)
    {
        unitName = name;
        gold = goldAmount;

        currentLocation = location;

        unitStats = stats;

        inventory = invent;
        equippedWeapon = weapon;
    }

    private void Awake()
    {
        inventory = GetComponent<Inventory>();

        unitStats = Instantiate(unitStats);
        unitStats.Initialize();
        gold = 0;
    }

    public void GetItem(Item item)
    {
        inventory.AddItem(item);
    }

    public void AddGold(int amount)
    {
        gold += amount;
    }

    public int getCurrentHealth()
    {
        return unitStats.health;
    }

    public Vector2Int getCurrentLocation()
    {
        return currentLocation;
    }


}