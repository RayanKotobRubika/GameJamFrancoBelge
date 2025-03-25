using System.Collections.Generic;
using UnityEngine;

public class Bud : MonoBehaviour
{
    protected int level;
    protected List<Flower> flowers = new List<Flower>();

    [SerializeField] private Vector2 _flowerSpawnWindow = new Vector2(3f, 5f);
    [SerializeField] private int _maxFlowers = 10;
}
