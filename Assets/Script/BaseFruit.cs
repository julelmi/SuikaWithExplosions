
using UnityEngine;


/*
 * Name: Juliana Mills
 * Date: 12/9/26
 * Function: Handles base behavior for the fruit
 */

public class BaseFruit : MonoBehaviour
{
    //Scriptable Object
    [Header("Scriptable Object")]
    [SerializeField] private FruitInfo fruitInfo;

    //Fruit events
    private float explosionTimer;
    public bool isRegistered = false;

    //Sprites and colliders
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] protected CircleCollider2D Collider;

    //Cloud Ref
    [SerializeField] private SpawnerCloud cloud;
    [SerializeField] private GameManager gameManager;

    private void Start()
    {
        
    }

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

    /// <summary>
    /// If the fruit touches a fruit with the same tag, they will destroy each other. 
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == gameObject.tag && isRegistered == false)
        {
            isRegistered = true;

            if (isRegistered) //Checks that the fruit is not a watermelon
            {
                gameManager.combinePos = transform.position; //Gets the position of the fruits as they combine
                gameManager.whichFruit = int.Parse(gameObject.tag); //Gets the string from the tag and turns it into an int
                gameManager.newFruit = gameManager.newFruit + 1;
                gameManager.CombineFruit();
                gameManager.AddScore();
                Destroy(gameObject);
            }
            else
            {
                Destroy(gameObject); //If the fruit is a watermelon, it will destroy without spawning a new fruit. This is not likely to be achievable. 
            }
        }
        else if (collision.gameObject.tag == gameObject.tag)
        {
            Destroy(gameObject);
        }
    }

}
