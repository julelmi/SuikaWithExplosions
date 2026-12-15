using System.Drawing;
using UnityEngine;

/*
 * Name: Juliana Mills
 * Date: 12/14/26
 * Function: Stores base infomation for the fruit, the sprite, should it explode, and the collider.
 */

[CreateAssetMenu(fileName = "FruitInfo", menuName = "Scriptable Objects/FruitInfo")]
public class FruitInfo : ScriptableObject
{
    public Sprite fruitSprite;
    public Sprite bombSprite;
    public bool shouldExplode;
    public CircleCollider2D fruitCollider;
}
