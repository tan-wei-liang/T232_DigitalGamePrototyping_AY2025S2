using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField]
    float delayInSeconds    = 2.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, delayInSeconds);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
