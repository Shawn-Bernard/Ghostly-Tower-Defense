using JetBrains.Annotations;
using UnityEngine;

[CreateAssetMenu(fileName = "Weapon Data", menuName = "Data/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [SerializeField] private Sprite slotSprite;
    [SerializeField] private int coinCost;
    [SerializeField] private int damageAmount;

    public Sprite SlotSprite => slotSprite;
    public int CoinCost => coinCost;

    public int DamageAmount => damageAmount;
}