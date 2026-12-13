using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Inventory : MonoBehaviour
{
    [SerializeField] private PlayerInputActions inputActions;
    [SerializeField] private Weapon[] loadout;
    [SerializeField] private int maxTowerCount;
    [SerializeField] private TowerEvent towerEvent;
    [SerializeField] private WeaponEvent selectedWeaponEvent;
    private List<Tower> activeTowers;

    [SerializeField] private float towerPlacementDistance;
    [SerializeField] private GameState gameplayState;
    [SerializeField] private StringEvent towersStringEvent;
    [SerializeField] private int currentCoins;
    [SerializeField] private int startingCoins;
    [SerializeField] private int maxCoins;
    [SerializeField] private intEvent rewardEvent;
    [SerializeField] private UnityEvent<int> onCoinChange;

    private void Awake()
    {
        activeTowers = new List<Tower>();
        currentCoins = startingCoins;
        onCoinChange?.Invoke(currentCoins);
    }

    private void Update()
    {
        if (towersStringEvent != null) towersStringEvent.RaiseEvent(activeTowers.Count.ToString(), maxTowerCount.ToString());
    }

    public void SelectSlot1()
    {
        SelectWeapon(0);
    }

    public void SelectSlot2()
    {
        SelectWeapon(1);
    }

    public void SelectSlot3()
    {
        SelectWeapon(2);
    }
    public void SelectSlot4()
    {
        SelectWeapon(3);
    }
    public void SelectSlot5()
    {
        SelectWeapon(4);
    }

    /// <summary>
    /// Select a weapon from loadout to place
    /// </summary>
    /// <param name="slotNumber"></param>
    private void SelectWeapon(int slotNumber)
    {
        if (loadout == null) return;
        Weapon selectableToPlace = loadout[slotNumber];

        if (selectableToPlace.GetCost() > currentCoins) return;

        if (activeTowers.Count <= maxTowerCount && currentCoins >= selectableToPlace.GetCost())
        {
            TakeOutCoins(selectableToPlace.GetCost());
            selectedWeaponEvent.RaiseEvent(Instantiate(selectableToPlace));
        }
    }

    public bool IsTowerTooClose(Tower tower)
    {
        if (tower == null)
            return false;

        foreach (Tower activeTower in activeTowers)
        {
            if (activeTower == null || activeTower == tower)
                continue;

            if (Vector2.Distance(
                tower.transform.position,
                activeTower.transform.position) <= towerPlacementDistance)
            {
                return true;
            }
        }

        return false;
    }
    private void AddTower(Tower tower)
    {
        if (activeTowers.Count >= maxTowerCount)
        {
            Debug.Log("too much");
            Destroy(tower);
            return;
        }
        towersStringEvent.RaiseEvent(activeTowers.Count.ToString(), maxTowerCount.ToString());
        activeTowers.Add(tower);
    }
    private void RemoveTower(Tower tower)
    {
        AddCoins(tower.GetCost());
        activeTowers.Remove(tower);
    }

    public void AddCoins(int amount)
    {
        currentCoins = Mathf.Clamp(currentCoins + amount, 0, maxCoins);
        onCoinChange?.Invoke(currentCoins);
    }

    public void TakeOutCoins(int amount)
    {
        currentCoins = Mathf.Clamp(currentCoins - amount, 0, maxCoins);
        onCoinChange?.Invoke(currentCoins);
    }

    public int GetCurrentCoins()
    {
        return currentCoins;
    }

    private void DisableInputs()
    {
        inputActions.Slot1PerformedEvent -= SelectSlot1;
        inputActions.Slot2PerformedEvent -= SelectSlot2;
        inputActions.Slot3PerformedEvent -= SelectSlot3;
        inputActions.Slot4PerformedEvent -= SelectSlot4;
        inputActions.Slot5PerformedEvent -= SelectSlot5;
    }

    private void EnableInputs()
    {
        inputActions.Slot1PerformedEvent += SelectSlot1;
        inputActions.Slot2PerformedEvent += SelectSlot2;
        inputActions.Slot3PerformedEvent += SelectSlot3;
        inputActions.Slot4PerformedEvent += SelectSlot4;
        inputActions.Slot5PerformedEvent += SelectSlot5;
    }
    private void OnEnable()
    {
        gameplayState.onEnterState += EnableInputs;
        gameplayState.onExitState += DisableInputs;

        towerEvent.registerEvent += AddTower;
        towerEvent.unregisterEvent += RemoveTower;

        rewardEvent.gameEvent += AddCoins;
    }

    private void OnDisable()
    {
        gameplayState.onEnterState -= EnableInputs;
        gameplayState.onExitState -= DisableInputs;

        towerEvent.registerEvent -= AddTower;
        towerEvent.unregisterEvent -= RemoveTower;

        rewardEvent.gameEvent -= AddCoins;
    }
}
