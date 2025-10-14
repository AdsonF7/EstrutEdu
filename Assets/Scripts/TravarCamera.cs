using UnityEngine;

public class TravarCamera : MonoBehaviour
{
    public Camera cam;

    void Start()
    {
        if (cam == null)
            cam = Camera.main;
    }

    void LateUpdate()
    {
        Vector3 dir = transform.position - cam.transform.position;
        dir.y = 0;
        transform.rotation = Quaternion.LookRotation(dir);
    }
}