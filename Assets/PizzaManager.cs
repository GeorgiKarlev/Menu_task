using System.Collections.Generic;
using UnityEngine;

public class PizzaManager : MonoBehaviour
{
    public static PizzaManager Instance;

    public int maxToppings;
    public List<string> selectedToppings = new List<string>();

    public GameObject toppingsPanel;

    private float currentPrice;   // ? ADD THIS

    private void Awake()
    {
        Instance = this;
    }

    public void SetToppingLimit(int amount)
    {
        maxToppings = amount;
        selectedToppings.Clear();

        // ? SET PRICE HERE
        switch (amount)
        {
            case 1: currentPrice = 14f; break;
            case 2: currentPrice = 15f; break;
            case 3: currentPrice = 16f; break;
            case 4: currentPrice = 17f; break;
            default: currentPrice = 0f; break;
        }

        toppingsPanel.SetActive(true);
    }

    public void ToggleTopping(string topping)
    {
        if (selectedToppings.Contains(topping))
        {
            selectedToppings.Remove(topping);
        }
        else
        {
            if (selectedToppings.Count >= maxToppings)
                return;

            selectedToppings.Add(topping);
        }
    }

    // ? REMOVE FLOAT PARAMETER
    public void AddPizzaToBasket()
    {
        if (selectedToppings.Count == 0)
            return;

        string description = "Pizza (" + string.Join(", ", selectedToppings) + ")";
        BasketManager.Instance.AddItem(description, currentPrice);

        toppingsPanel.SetActive(false);
        selectedToppings.Clear();
    }
}
