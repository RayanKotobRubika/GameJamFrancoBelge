using System;
using UnityEngine;

namespace _Scripts.UI
{
    public class FlowerHUD : MonoBehaviour
    {
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private SpriteRenderer[] flowerQueue;
        [SerializeField] private Color transparentColor;
        [SerializeField] private Color[] flowerColorByLevel;

        public void UpdateFlowerQueue()
        {
            for (int i = 0; i < flowerQueue.Length; i++)
            {
                print("i : " + i);
                print("FlowerCount : " + inventory.Flowers.Count);
                if(i<inventory.Flowers.Count)
                {
                    flowerQueue[i].color = flowerColorByLevel[inventory.Flowers[i].Level];
                }
                else flowerQueue[i].color = transparentColor;
            }
        }

        public void Update()
        {
            UpdateFlowerQueue();
        }
    }
}
