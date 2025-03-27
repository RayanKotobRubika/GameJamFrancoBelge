using System;
using UnityEngine;

namespace _Scripts.UI
{
    public class FlowerHUD : MonoBehaviour
    {
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private SpriteRenderer sproutUI;
        [SerializeField] private SpriteRenderer[] flowerQueue;
        [SerializeField] private Color transparentColor;
        [SerializeField] private Color[] flowerColorByLevel;

        public void UpdateFlowerQueue()
        {
            for (int i = 0; i < flowerQueue.Length; i++)
            {
                if(i<inventory.Flowers.Count)
                {
                    flowerQueue[i].color = flowerColorByLevel[inventory.Flowers[i].Level];
                }
                else flowerQueue[i].color = transparentColor;
            }

            if (inventory.Flowers.Count == flowerQueue.Length)
            {
                sproutUI.gameObject.SetActive(true);
                sproutUI.color = flowerColorByLevel[inventory.Flowers[0].Level];
            }
            else sproutUI.gameObject.SetActive(false);
        }

        public void Update()
        {
            UpdateFlowerQueue();
        }
    }
}
