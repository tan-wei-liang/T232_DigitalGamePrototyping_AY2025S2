using UnityEngine;

public class Enemy_Sunflower : MonoBehaviour
{
	[SerializeField]
	GameObject explosion	= null;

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
		//Check if it collides with the lava
		if (collision.gameObject.CompareTag("Lava"))
		{
			//destroy the enemy object
			Destroy(gameObject);

			//create an explosion effect
			GameObject explo = Instantiate(explosion, transform.position, transform.rotation);

			//remove the explosion after 5 seconds
			Destroy(explo, 5.0f);
		}
	}
}
