using UnityEngine;

/*
 * Name: Juliana Mills
 * Date: 12/8/26
 * Function: Destroys the display fruit after it has been dropped
 */

public class DisplayFruit : MonoBehaviour
{

    [SerializeField] public SpawnerCloud cloud;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void DestroySelf()
    {
        if (cloud.hasSpawned == true)
        {
            Destroy(gameObject);
        }
    }
}
