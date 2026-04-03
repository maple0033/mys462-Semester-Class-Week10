using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class CookieScript : MonoBehaviour
{
    public bool isOnCookie = false;
    private Vector3 currentMousePosition;
    public string baseName;
    private List<Toppings> toppingsOnCookie = new List<Toppings>();
    
    public TextMeshProUGUI CookieTITLE;

    public TextMeshProUGUI FinalUIText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    
    // Update is called once per frame
    void Update()
    {
       
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Topping"))
        {
            isOnCookie = true;
            
            ClickandDrag toppingbeingaccesed = other.GetComponent<ClickandDrag>(); //access the topping
            //which one has the click and drag script bc the toppings always haev this
            
            toppingsOnCookie.Add(toppingbeingaccesed.toppingData); //add topping to list
            int toppingLimit = toppingbeingaccesed.toppingData.ToppingLimit; //acces topping limit in the object with Click and Drag Script
           //check how many toppings of specific kind
           //access the SO topping limit soo that we can cross check it there
            int toppinglimitcount = 0;
            foreach (Toppings toppings in toppingsOnCookie)
            {
                if (toppings == toppingbeingaccesed.toppingData)
                {
                    toppinglimitcount++;
                }
            }
            
            if (toppinglimitcount >= toppingLimit)
            {
                FinalUIText.gameObject.SetActive(true); //turn on STOP text when its the topping limit over
            }
            else
            {
                FinalUIText.gameObject.SetActive(false);
                
            }
            
            UpdateUI();
        }
        
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Topping"))
        {
            isOnCookie = false;
            ClickandDrag toppingbeingaccesed = other.GetComponent<ClickandDrag>();
            toppingsOnCookie.Remove(toppingbeingaccesed.toppingData);
            
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        string cookieName = baseName; //lets make a new cookie name
        foreach (Toppings topping in toppingsOnCookie)
        {
            // add the flavor type (enum) to the name
            cookieName += topping.cookieflavorType.ToString(); //we gotta make it a string
            //beacuse enums are not strings!

        }

        cookieName = cookieName + " Cookie";
        CookieTITLE.text = cookieName; //add it to UI!
    }
}
