using UnityEngine;
using UnityEngine.Events;

public enum WeaponState
{
    active,// normal shooting mode
    inactive, // being placed
    selected, // when placed and player clicks on them
    offField // to hide
}
public class Weapon : MonoBehaviour, ISelectable
{
    [SerializeField] WeaponData weaponData;

    [SerializeField] protected UnityEvent onSelectedWeapon;
    [SerializeField] protected UnityEvent onUnselectedWeapon;
    [SerializeField] protected UnityEvent onPickUp;
    [SerializeField] protected UnityEvent onPlaced;

    [Header("Weapon State Related")]
    [SerializeField] protected WeaponState currentState;
    public WeaponState CurrentState => currentState;

    public virtual void Selected()
    {
        onSelectedWeapon?.Invoke();
    }

    public virtual void Unselected()
    {
        onUnselectedWeapon?.Invoke();
    }
    public void PickUp()
    {
        onPickUp?.Invoke();
    }

    public void Place()
    {
        onPlaced?.Invoke();
    }

    public void ChangeState(WeaponState newState)
    {
        switch (newState)
        {
            case WeaponState.active:
                currentState = WeaponState.active;
                break;
            case WeaponState.inactive:
                currentState = WeaponState.inactive;
                break;
            case WeaponState.selected:
                currentState = WeaponState.selected;
                break;
            case WeaponState.offField:
                currentState = WeaponState.offField;
                break;
        }
    }

    public int GetCost()
    {
        return weaponData.CoinCost;
    }

}
