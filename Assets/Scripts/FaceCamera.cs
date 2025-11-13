using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    Transform cameraTrans = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cameraTrans = Camera.main.transform;    
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 lookAt = new Vector3(cameraTrans.position.x, transform.position.y, cameraTrans.position.z);
        transform.LookAt(lookAt);
    }
}
