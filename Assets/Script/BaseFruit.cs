
using UnityEngine;


/*
 * Name: Juliana Mills
 * Date: 12/8/26
 * Function: Handles base behavior for the fruit
 */

public class BaseFruit : MonoBehaviour
{
    //Scriptable Object
    [Header("Scriptable Object")]
    [SerializeField] private FruitInfo fruitInfo;

    //Fruit events
    private float explosionTimer;


    //Sprites and colliders
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] protected CircleCollider2D Collider;

    //Cloud Ref
    [SerializeField] private SpawnerCloud cloud;


    /// <summary>
    /// Sets the fruiit mesh when it spanws. 
    /// </summary>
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

    private void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == gameObject.tag)
        {
            Destroy(gameObject);
        }
    }

}
