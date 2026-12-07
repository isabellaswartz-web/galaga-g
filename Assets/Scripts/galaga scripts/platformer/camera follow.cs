using UnityEngine;

public class camerafollow : MonoBehaviour
{
    public float followSpeed = 2f;
    public Transform target;
    public float yOffset = -4f;


    void Update()
    {
        Vector3 newPOs = new Vector3(target.position.x, target.position.y, -10f);
        transform.position = Vector3.Slerp(transform.position, newPOs, followSpeed * Time.deltaTime);
        transform.position = new Vector3(transform.position.x,Mathf.Clamp(transform.position.y, -.9f, 10000), -10f);
    }
}
