using UnityEngine;

public class carro : MonoBehaviour
{
    public Rigidbody body;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        body.AddForce(0, 0, 50);
    }
}
