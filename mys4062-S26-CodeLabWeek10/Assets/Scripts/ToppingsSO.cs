using UnityEngine;

[CreateAssetMenu(fileName = "Toppings", menuName = "Scriptable Objects/Toppings")]
public class Toppings : ScriptableObject
{
    public enum FlavorType { Choco, Nutty, Mallow, Caramel }
    public string toppingName;
    public FlavorType cookieflavorType; //remember to mention this because you gotta set it
    //TODO: set topping limit
    public int ToppingLimit;

}
