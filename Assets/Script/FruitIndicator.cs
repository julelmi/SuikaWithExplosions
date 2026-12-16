using UnityEngine;
using System.Collections.Generic;

public class FruitIndicator : MonoBehaviour
{
    //Array
    public GameObject[] fruitObj; //Stores all the display fruits
    public GameObject[] nextObj; //Stores all the next fruits

    private List<GameObject> displayFruit = new List<GameObject>();
    private List<GameObject> queueFruit = new List<GameObject>();

    private GameObject currFruit;
    private GameObject queuedFruit;
    

    [Header("FruitSlots")]
    [SerializeField] private GameObject currentFruitSlot;
    [SerializeField] private GameObject nextFruitSlot;

    public int fruitNum;
    public bool hasLoaded;
    private int nextFruit;


    private void Start()
    {
        fruitNum = Random.Range(0, 5);
        currFruit = Instantiate(fruitObj[fruitNum], currentFruitSlot.transform.position, fruitObj[0].transform.rotation);
        nextFruit = Random.Range(0, 5);
        queuedFruit = Instantiate(nextObj[nextFruit], nextFruitSlot.transform.position, fruitObj[0].transform.rotation);
    }

    public void LoadFruit()
    {
        
        if (hasLoaded == false)
        {
            currFruit = Instantiate(fruitObj[fruitNum], transform.position, fruitObj[0].transform.rotation);
            nextFruit = Random.Range(0, 5);
            queuedFruit = Instantiate(nextObj[nextFruit], nextFruitSlot.transform.position, fruitObj[0].transform.rotation);
        }
    }

    public void DestroyLoadedFruit()
    {
        Destroy(currFruit);
        fruitNum = nextFruit;
        Destroy(queuedFruit);
    }
}
