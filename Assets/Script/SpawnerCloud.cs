using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


/*
 * Name: Juliana Mills
 * Date: 12/14/26
 * Function: Handles cloud position and fruit spawning
 */

public class SpawnerCloud : MonoBehaviour

{
    //Array
    public GameObject[] fruitObj; //Stores all the fruits
    private List<GameObject> spawnedFruits = new List<GameObject>();

    //Position checks
    public Vector3 currXPos; //Position of where the cloud is on the x

    //Fruit spawn checks
    public bool hasSpawned; //Checks if the fruit has spawned
    private bool canDrop = true;

    //Present fruit checks
    


    [Header("Inputs")]
    [SerializeField] private InputActionReference clickAction;
    [SerializeField] private InputActionReference pointerPosAction;

    [Header("Transforms")]
    [SerializeField] private RectTransform panelTransform;
    [SerializeField] private RectTransform canvasTransform;
    [SerializeField] private RectTransform objTransform;
    [SerializeField] private GameObject worldObj;
    [SerializeField] private Vector2 canvasPos;
    [SerializeField] private FruitIndicator fruitInd;

    [Header("Camera")]
    [SerializeField] private Camera camera;


    private Vector2 offset;
    private bool isDragging;
    private int fruitNum;
    public bool isPaused = false;

    public static SpawnerCloud instance { get; private set; } //singleton instance

    private void Awake()
    {
        if (instance != null && instance != this) //If there is another instance already, deletes this instance
        {
            Destroy(this);
        }
        else
        {
            instance = this;
        }
    }

    private bool IsPointerOverObject(Vector2 pointerPos)
    {
        return RectTransformUtility.RectangleContainsScreenPoint(objTransform, pointerPos, camera);
    }
    
    /// <summary>
    /// Gets the position of the object that is grabbed
    /// </summary>
    /// <param name="ctx"></param>
    private void OnTouchStarted(InputAction.CallbackContext ctx)
    {
        var pointerPos = pointerPosAction.action.ReadValue<Vector2>();

        if (IsPointerOverObject(pointerPos) && isPaused == false)
        {
            isDragging = true;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasTransform, pointerPos, camera, out var localPos);

            offset = panelTransform.anchoredPosition - localPos;
        }

        
    }

    /// <summary>
    /// Gets the local position and sets the x value of the object while dragging while x is less than -447 and greater than -453
    /// </summary>
    /// <param name="ctx"></param>
    private void OnPointMoved(InputAction.CallbackContext ctx)
    {
        if (!isDragging && isPaused == false) return; //Returns one the player stops dragging

        var pointerPos = ctx.ReadValue<Vector2>();

        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasTransform, pointerPos, camera, out var localPos);

        float yPos = (panelTransform.anchoredPosition).y;
        float xPos = (localPos + offset).x;

        

        if (xPos < 220 && xPos > -450 && isPaused == false) //Stops the cloud from going over the outside of the bin. 
        {
            panelTransform.anchoredPosition = new Vector2(xPos, yPos);
        }


    }

    /// <summary>
    /// Sets is dragging to false when the player lets go
    /// </summary>
    /// <param name="ctx"></param>
    private void OnTouchCanceled(InputAction.CallbackContext ctx)
    {
        if (canDrop == true && isDragging == true && isPaused == false)
        {
            SpawnFruit();
            hasSpawned = false;
            fruitInd.LoadFruit();
            canDrop = false;
            isDragging = false;
            StartCoroutine(SpawnTimer());
        }
    }

    private void OnEnable()
    {
        clickAction.action.started += OnTouchStarted;
        clickAction.action.canceled += OnTouchCanceled;
        pointerPosAction.action.performed += OnPointMoved;
    }

    private void OnDisable()
    {
        clickAction.action.started -= OnTouchStarted;
        clickAction.action.canceled -= OnTouchCanceled;
        pointerPosAction.action.performed -= OnPointMoved;

        isDragging = false;
    }

    private void Update()
    {
        
    }

    /// <summary>
    /// Spawns a random fruit from the cloud from the array if a fruit is not in the cloud
    /// </summary>
    private void SpawnFruit()
    {
        fruitNum = fruitInd.fruitNum;

        if (hasSpawned == false)
        {
            Instantiate(fruitObj[fruitNum], transform.position, fruitObj[0].transform.rotation); //Spawns a random fruit if one has not spawned yet
            hasSpawned = true;
            fruitInd.DestroyLoadedFruit();
        }
    }

    IEnumerator SpawnTimer()
    {
        yield return new WaitForSeconds(.75f);
        canDrop = true;
    }
}
