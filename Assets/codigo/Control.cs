using UnityEngine;
using UnityEngine.EventSystems;

public class Control : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame


    public bool isDown = false;
    public void PressToLeft()
    {
        isDown = true;
    }


    public Rigidbody rigidbody;
    public void MoveLeft()
    {
        rigidbody.AddForce(-5, 0, 0);
    }

    public void MoveRight()
    {
        rigidbody.AddForce(5, 0, 0);
    }

    void Update()
    {

    }
}

public class ButtonPressDetector : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    // Called when the button is pressed down
    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("Button is being pressed down!");
        // You can trigger animations, sounds, etc. here
    }

    // Called when the button is released
    public void OnPointerUp(PointerEventData eventData)
    {
        Debug.Log("Button released!");
        // You can trigger release actions here
    }
}