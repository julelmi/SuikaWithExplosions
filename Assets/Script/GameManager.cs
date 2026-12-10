using UnityEngine;


public class GameManager : MonoBehaviour
{
    public int newFruit = 0; //Checks if new fruit has been combines
    public GameObject[] fruitObj; //stores all the current fruits
    public int whichFruit = 0; //Checks the enum of which fruit it is that has spawned
    public Vector3 combinePos; //Position of where a new fruit will spawn once they combine
    public bool canCombine;

   

    public void CombineFruit()
    {
        if (newFruit == 2)
        {
            newFruit = newFruit - 2;
            canCombine = false;
            Instantiate(fruitObj[whichFruit + 1], combinePos, fruitObj[0].transform.rotation);
        }
    }

}
