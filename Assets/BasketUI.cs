
using UnityEngine;
using TMPro;

public class BasketUI : MonoBehaviour
{
    public Transform contentParent;      // Content
    public GameObject basketItemPrefab;  // Prefab
    public TMP_Text totalText;

    private void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        // Clear old UI items
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);

        // Create new UI items
        foreach (var item in BasketManager.Instance.items)
        {
            GameObject go = Instantiate(basketItemPrefab, contentParent);
            go.GetComponent<TMP_Text>().text =
                $"{item.itemName} - {item.price:0.00} €";
        }

        totalText.text =
            $"Total: {BasketManager.Instance.totalPrice:0.00} €";
    }
}
