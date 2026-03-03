using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class BasketManager : MonoBehaviour
{
    public static BasketManager Instance;

    // ✅ FIX FOR ERROR 1
    public List<BasketItem> items = new List<BasketItem>();

    // ✅ FIX FOR ERROR 2
    public float totalPrice = 0f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddItem(string name, float price)
    {
        items.Add(new BasketItem(name, price));
        totalPrice += price;
    }
}
