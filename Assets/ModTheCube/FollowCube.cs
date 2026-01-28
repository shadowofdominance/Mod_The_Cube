using UnityEngine;

public class FollowCube : MonoBehaviour
{
    public GameObject player;
    public Vector3 cameraOffset = new Vector3(6.5f, 7.5f, -2.5f);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = player.transform.position + cameraOffset;
    }
}
