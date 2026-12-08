using Unity.VisualScripting;
using UnityEngine;


/*
 * Name: Juliana Mills
 * Date: 12/2/26
 * Function: Handles base behavior for the fruit
 */

public class BaseFruit : MonoBehaviour
{
    //Scriptable Object
    [Header("Scriptable Object")]
    [SerializeField] private FruitInfo fruitInfo;

    //Fruit events
    private bool inCloud = true;
    private float explosionTimer;
    private Vector3 fruitPos;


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
        if (inCloud == true)
        {
            
        }
    }

}
