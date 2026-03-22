using UnityEngine;

public class PlayerController : MonoBehaviour
{
 

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private const float speed = 5.0f;
    private const float rotationSpeed =125.0f;


    void Start()
    {
    
    }

    // Update is called once per frame
    void Update()
    {

        // we will move player or car forward
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        this.transform.Translate(new Vector3(0f, 0f, verticalInput * Time.deltaTime * speed));
        this.transform.Rotate(new Vector3(0f, horizontalInput * rotationSpeed*Time.deltaTime, 0f));


    }
}
