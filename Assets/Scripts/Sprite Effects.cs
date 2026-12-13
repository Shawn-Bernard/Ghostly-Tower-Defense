using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SpriteEffects : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    [Header("Color Effects")]
    private Color orginalColor;
    private Material orginalMaterial;
    [SerializeField] private bool usingFlash;
    [SerializeField] private Material flashMaterial; // Used for white flash

    [SerializeField] private float changeWaitTime;
    [SerializeField] private List<Color> spriteColorEffect;

    [SerializeField] private bool usingForLoop; // Used if you want to go through the list again
    [SerializeField] private int loopCount;
    private Coroutine colorChangeLoop;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        orginalColor = spriteRenderer.color;
        orginalMaterial = spriteRenderer.material;
    }

    public void ColorEffect()
    {
        if (spriteColorEffect == null || spriteColorEffect.Any(color => color == null)) return;
        if (colorChangeLoop != null) 
        {
            StopCoroutine(colorChangeLoop); 
            colorChangeLoop = null;
        }
        colorChangeLoop = usingForLoop
        ? StartCoroutine(ForLoopColorChange())
        : StartCoroutine(ColorListChange());
    }

    private IEnumerator ColorListChange()
    {
        foreach (var color in spriteColorEffect)
        {
            if (usingFlash)
            {
                ChangeMaterial(flashMaterial);
                if (spriteRenderer != null && 
                    spriteRenderer.material.color == color) 
                    spriteRenderer.material.color = color;
            }
            ChangeColor(color);
            yield return new WaitForSeconds(changeWaitTime);
        }
        ChangeColor(orginalColor);
        ChangeMaterial(flashMaterial);
        colorChangeLoop = null;
    }
    private IEnumerator ForLoopColorChange()
    {
        for (int i = 0; i < loopCount; i++)
        {
            foreach (var color in spriteColorEffect)
            {
                if (color == Color.white)
                {
                    ChangeMaterial(flashMaterial);
                    if (spriteRenderer != null &&
                        spriteRenderer.material.color == color)
                        spriteRenderer.material.color = color;
                }
                else ChangeMaterial(orginalMaterial);
                ChangeColor(color);
                yield return new WaitForSeconds(changeWaitTime);
            }
        }
        ChangeColor(orginalColor);
        ChangeMaterial(orginalMaterial);
        colorChangeLoop = null;
    }

    private void ChangeColor(Color color)
    {
        if (spriteRenderer == null || spriteRenderer.color == color) return;
        spriteRenderer.color = color;
    }
    private void ChangeMaterial(Material material)
    {
        if (spriteRenderer == null || spriteRenderer.material == material) return;
        spriteRenderer.material = material;
    }
}


public class ColorEffectType
{

}
