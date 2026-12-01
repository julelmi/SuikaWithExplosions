using System.Drawing;
using UnityEngine;

[CreateAssetMenu(fileName = "FruitInfo", menuName = "Scriptable Objects/FruitInfo")]
public class FruitInfo : ScriptableObject
{
    public Sprite fruitSprite;
    public bool shouldExplode;
    public CircleCollider2D fruitCollider;
}
