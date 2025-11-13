using UnityEngine;

public class EnemyTurret : MonoBehaviour
{
	[SerializeField]
	float shootRate			= 0.5f;
	[SerializeField]
	float countdown			= 0.0f;
	[SerializeField]
	Transform playerTrans	= null;
	[SerializeField]
	float detectDist		= 10.0f;
	[SerializeField]
	GameObject bulletPrefab = null;
	[SerializeField]
	Transform spawnPoint	= null;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
		GameObject playerObj	= GameObject.FindGameObjectWithTag("Player");
		playerTrans				= playerObj.transform;
	}

    // Update is called once per frame
    void Update()
	{
		// calculate distance between player and turret
		float dist = Vector3.Distance(playerTrans.position, transform.position);
		if (dist < detectDist)
		{
			//turn to look at player
			transform.LookAt(new Vector3(playerTrans.position.x, transform.position.y, playerTrans.position.z));

			//timer
			if (countdown <= 0)
			{
				countdown = shootRate;
				//spawn bullets a certain rate
				Instantiate(bulletPrefab, spawnPoint.position, spawnPoint.rotation);
			}
			countdown -= Time.deltaTime;
		}
	}
}
