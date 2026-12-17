
using System.Collections;
using Unity.Mathematics;
using UnityEngine;


/*
 * Name: Juliana Mills
 * Date: 12/16/26
 * Function: Handles base behavior for the fruit
 */

public class BaseFruit : MonoBehaviour
{
    //Scriptable Object
    [Header("Scriptable Object")]
    [SerializeField] private FruitInfo fruitInfo;

    //Fruit events

    private float explosionTime = 10f;
    private int explosionsOn = 0;
    public bool isRegistered = false; //extra preventative mesure to make sure combine fruit doesn't run twice 
    private bool heightCheck = false; //Checks the current height of the fruit to make sure it isn't too high
    private float explosionForce = 20f;
    private Vector3 explodeDirection = new Vector3(1,1,0);
    private bool isExploding = false;

    //Sprites and colliders
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] protected CircleCollider2D Collider;
    [SerializeField] private Rigidbody2D rb;


    /// <summary>
    /// Prevents the fruit from triggering a game over when it falls
    /// </summary>
    private void Start()
    {
        explosionsOn = PlayerPrefs.GetInt("Explosions", 1);
        StartCoroutine(FallDelay());

        if (explosionsOn == 1 && fruitInfo.shouldExplode == true)
        {
            StartCoroutine(ExplodeTimer());
        }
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


    /// <summary>
    /// Checks that the fruit is not heigher than it is supposed to be
    /// </summary>
    private void Update()
    {
        if (transform.position.y >= OverlapCheck.instance.maxHeight.y && heightCheck == true) //If the fruit is higher than the overlap box, trigger a game over.
        {
            GameManager.instance.GameOver();
        }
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

            if (collision.gameObject.tag != "10") //Checks that the fruit is not a watermelon
            {
                GameManager.instance.combinePos = transform.position; //Gets the position of the fruits as they combine
                GameManager.instance.whichFruit = int.Parse(gameObject.tag); //Gets the string from the tag and turns it into an int
                GameManager.instance.newFruit = GameManager.instance.newFruit + 1;
                GameManager.instance.CombineFruit();
                if (isExploding == true) //Stops the hiss sound from playing if the bomb is defused
                {
                    AudioPlayer.instance.HissSoundStop();
                    AudioPlayer.instance.DefuseSound();
                    isExploding = false;
                }
                Destroy(gameObject);
            }
            else if (collision.gameObject.tag == "10")
            {
                Destroy(gameObject); //If the fruit is a watermelon, it will destroy without spawning a new fruit. This is not likely to be achievable. 
            }
        }
        else if (collision.gameObject.tag == gameObject.tag) //Backup just in case the register somehow doesn't work
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Adds force, which will push other fruits
    /// </summary>
    private void Explode()
    {
        if (isExploding == true)
        {
            heightCheck = false; //Prevents the bombs themselves from being able to trigger a game over
            rb.AddForce(explodeDirection * explosionForce, ForceMode2D.Impulse);
            AudioPlayer.instance.ExplosionSound();
        }
    }

    /// <summary>
    /// Adds a delay for when the fruit can start checking if it is too high
    /// </summary>
    /// <returns></returns>
    IEnumerator FallDelay()
    {
        yield return new WaitForSeconds(2f);
        heightCheck = true;
    }

    /// <summary>
    /// Sets the sprite to a bomb and triggers the countdown timer
    /// </summary>
    /// <returns></returns>
    IEnumerator ExplodeTimer()
    {
        yield return new WaitForSeconds(explosionTime);
        isExploding = true;
        AudioPlayer.instance.HissSoundStart();
        spriteRenderer.sprite = fruitInfo.bombSprite;
        StartCoroutine(StartExploding());
    }

    /// <summary>
    /// Triggers explosion, hides the sprite, then destroys the object
    /// </summary>
    /// <returns></returns>
    IEnumerator StartExploding()
    {
        yield return new WaitForSeconds(5f);
        Explode();
        spriteRenderer.sprite = null;
        yield return new WaitForSeconds(5f);
        Destroy(gameObject);
    }
}
