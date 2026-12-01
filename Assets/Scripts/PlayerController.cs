using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public int Speed = 20;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Move Vehicle forward
        transform.Translate(Vector3.forward * Time.deltaTime * Speed);
    }
}
