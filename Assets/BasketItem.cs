using TMPro;
using UnityEngine;



[System.Serializable]
public class BasketItem
{
    public string itemName;
    public float price;

    public BasketItem(string itemName, float price)
    {
        this.itemName = itemName;
        this.price = price;
    }
}
