using Unity.VisualScripting;
using UnityEngine;

/*
 * Name: Juliana Mills
 * Date: 12/14/26
 * Function: If a fruit goes above the y location of where this is placed, the game will end
 */


public class OverlapCheck : MonoBehaviour
{
    public static OverlapCheck instance { get; private set; } //singleton instance

    public Vector2 maxHeight;
    [SerializeField] private BoxCollider2D boxCollider;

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

        maxHeight = transform.position;

    }

}
