using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
	[SerializeField]
	float bulletSpeed	= 20.0f;
	[SerializeField] 
	float delayTime		= 3.0f;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		//delay time regardless of hit
		Destroy(gameObject, delayTime);
	}

    // Update is called once per frame
    void Update()
	{
		//move along the z axis with a constant speed
		transform.Translate(0f, 0f, bulletSpeed * Time.deltaTime);
	}
}
