using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    [SerializeField] WeaponData weaponData;
    [SerializeField] Weapon weapon;
    [SerializeField] private TextMeshProUGUI coinInfo;
    [SerializeField] private Image weaponImage;

    private void Awake()
    {
        coinInfo = GetComponentInChildren<TextMeshProUGUI>();
        weaponImage = GetComponent<Image>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetImage();
        SetCost();
    }

    public void SetImage()
    {
        weaponImage.sprite = weaponData.SlotSprite;
    }

    public void SetCost()
    {
        coinInfo.text = $"{weaponData.CoinCost}";
    }
}
