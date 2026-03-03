using UnityEngine;

public class FoodButton : MonoBehaviour
{
    public string foodName;
    public float price;

    public void AddFoodToBasket()
    {
        BasketManager.Instance.AddItem(foodName, price);
    }
}
