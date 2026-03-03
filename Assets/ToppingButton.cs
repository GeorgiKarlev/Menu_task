using UnityEngine;

public class ToppingButton : MonoBehaviour
{
    public string toppingName;

    public void Toggle()
    {
        PizzaManager.Instance.ToggleTopping(toppingName);
    }
}
