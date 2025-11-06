using UnityEngine;

public class Enem_ChilliKing : MonoBehaviour
{
	[SerializeField]
	GameObject explosion	= null;
	[SerializeField]
	float destroyMagnitude	= 10.0f;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
	private void OnCollisionEnter(Collision collision)
	{
		//check if the impact force is strong enough
		if (collision.relativeVelocity.magnitude > destroyMagnitude)
		{
			Destroy(gameObject);

			//create an explosion effect that lasts 5 seconds
			GameObject explo	= Instantiate(explosion, transform.position, transform.rotation);

			//remove the explosion after 5 seconds
			Destroy(explo, 5.0f);
		}
	}

}
