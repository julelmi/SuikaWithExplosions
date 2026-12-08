using UnityEngine;
using System.Collections.Generic;

/*
 * Name: Juliana Mills
 * Handles the spawning of the next fruit in the list
 * 
 */

public class NextFruit : MonoBehaviour
{

    public GameObject[] fruitObj; //Stores all the fruits

    private List<GameObject> displayFruit = new List<GameObject>();

    public int nextFruit;

    public int fruitNum;
    public bool hasLoaded;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nextFruit = Random.Range(0, 5);
    }

    public void NextRandomFruit()
    {

    }
}
