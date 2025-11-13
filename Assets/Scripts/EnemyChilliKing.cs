using UnityEngine;

public class EnemyChilliKing : MonoBehaviour
{
	[SerializeField]
	Transform player			= null;
	[SerializeField] 
	float minDistanceFromPlayer = 15.0f;
	[SerializeField] 
	float moveSpeed				= 2.0f;
	[SerializeField]
	GameObject explosionPrefab	= null;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		//get the player's transform
		player	= GameObject.FindGameObjectWithTag("Player").transform;
	}

    // Update is called once per frame
    void Update()
	{
		ChasePlayer();
	}

	void ChasePlayer()
	{
		if (Vector3.Distance(transform.position, player.position) <= minDistanceFromPlayer)
		{
			// track player’s X and Z while keeping enemy’s Y
			Vector3 playerPos	= new Vector3(player.position.x, transform.position.y, player.position.z);

			// face and move toward the player
			transform.LookAt(playerPos);
			transform.Translate(0f, 0f, moveSpeed * Time.deltaTime);
		}
	}
	private void OnCollisionEnter(Collision collision)
	{
		//check if the other object has a tag called Bullet
		if (collision.gameObject.CompareTag("Bullet"))
		{
			Destroy(collision.gameObject);  //remove the bullet
			Destroy(gameObject);            //remove the enemy
			GameObject explosionObj	= Instantiate(explosionPrefab, transform.position, transform.rotation);
			Destroy(explosionObj, 2.0f);
		}
	}

}
