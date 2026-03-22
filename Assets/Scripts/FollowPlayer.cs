using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    GameObject player;

    private Vector3 offset = new(0, 5f, -10f);
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
      transform.position=player.transform.position + offset;
 
    }
}
