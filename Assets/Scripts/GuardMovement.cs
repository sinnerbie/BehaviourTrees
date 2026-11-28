using UnityEngine;

public class GuardMovement : MonoBehaviour
{
    public float speed = 10;
    public float rotSpeed = 10;

    void Update()
    {
        float xMov = Input.GetAxisRaw("Horizontal");
        if (xMov != 0)
            transform.Translate(Vector3.right * xMov * speed * Time.deltaTime, Space.World);

        float zMov = Input.GetAxisRaw("Vertical");
        if (zMov != 0)
            transform.Translate(Vector3.forward * zMov * speed * Time.deltaTime, Space.World);

        Vector3 direction = new Vector3(transform.position.x + xMov * 10, transform.position.y, transform.position.z + zMov * 10) - transform.position;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotSpeed * Time.deltaTime);
    }
}
