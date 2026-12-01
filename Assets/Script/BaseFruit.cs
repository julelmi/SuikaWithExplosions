using UnityEngine;

public class BaseFruit : MonoBehaviour
{
    [Header("Scriptable Object")]
    [SerializeField] private FruitInfo fruitInfo;

    private bool inCloud;
    private float explosionTimer;

    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] protected CircleCollider2D Collider;

    private void OnValidate()
    {
        //Exit if no fruit data is assigned
        if (fruitInfo == null)
        {
            return;
        }

        //Set the sprite
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = fruitInfo.fruitSprite;
        }

        if (Collider != null)
        {
            Collider = fruitInfo.fruitCollider;
        }
    }
}
