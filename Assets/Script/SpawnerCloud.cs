using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


/*
 * Name: Juliana Mills
 * Date: 12/8/26
 * Function: Handles cloud position and fruit spawning
 */

public class SpawnerCloud : MonoBehaviour

{
    //Array
    public GameObject[] fruitObj; //Stores all the fruits
    private List<GameObject> spawnedFruits = new List<GameObject>();

    //Position checks
    public Vector3 currXPos; //Position of where the cloud is on the x
    private Vector2 spawnPos; //Position of where the cloud wll spawn fruit from

    //Fruit spawn checks
    private bool newFruit; 
    public bool hasSpawned; //Checks if the fruit has spawned
    private int whichFruit; //Checks the enum of which fruit it is that has spawned
    private bool canDrop = true;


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

        if (IsPointerOverObject(pointerPos))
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
        if (!isDragging) return; //Returns one the player stops dragging

        var pointerPos = ctx.ReadValue<Vector2>();

        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasTransform, pointerPos, camera, out var localPos);

        float yPos = (panelTransform.anchoredPosition).y;
        float xPos = (localPos + offset).x;

        

        if (xPos < -448 && xPos > -452) //Stops the cloud from going over the outside of the bin. 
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
        isDragging = false;
        if (canDrop == true)
        {
            SpawnFruit();
            hasSpawned = false;
            fruitInd.LoadFruit();
            canDrop = false;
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
