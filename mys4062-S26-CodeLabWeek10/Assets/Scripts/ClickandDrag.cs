using UnityEngine;

public class ClickandDrag : MonoBehaviour
{
    private Vector3 currentMousePosition;
    public Toppings toppingData;
    
    void Start()
    {
        
    }
    //TODO: enable clicking and dragging 
    private void OnMouseDrag()
    {
        transform.position = GetMousePosition();
    }

    Vector3 GetMousePosition() //this function lets you check if the mouse drags 
    {
        currentMousePosition =  Input.mousePosition;
        currentMousePosition.z = Camera.main.WorldToScreenPoint(transform.position).z;
        currentMousePosition = Camera.main.ScreenToWorldPoint(currentMousePosition);
        //this is gonna take the position on the screen and put it back to the world

        return currentMousePosition; 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
