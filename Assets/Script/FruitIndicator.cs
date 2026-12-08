using UnityEngine;
using System.Collections.Generic;

public class FruitIndicator : MonoBehaviour
{
    //Array
    public GameObject[] fruitObj; //Stores all the fruits

    private List<GameObject> displayFruit = new List<GameObject>();

    private GameObject currFruit;

    public int fruitNum;
    public bool hasLoaded;

    private void Start()
    {
        LoadFruit();
    }

    public void LoadFruit()
    {
        fruitNum = Random.Range(0, 5);

        if (hasLoaded == false)
        {
            currFruit = Instantiate(fruitObj[fruitNum], transform.position, fruitObj[0].transform.rotation);
        }
    }

    public void DestroyLoadedFruit()
    {
        Destroy(currFruit);
    }
}
