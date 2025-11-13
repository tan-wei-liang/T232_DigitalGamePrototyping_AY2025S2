using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
	[SerializeField]
	GameObject bulletPrefab		= null;
	[SerializeField] 
	Transform muzzle			= null;
	[SerializeField]
	Vector3 shootingForce		= new Vector3(0f, 0f, 500f);
	[SerializeField]
	float destroyDelay			= 2.0f;
	[SerializeField]
	ParticleSystem muzzleFlash	= null;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		
	}

    // Update is called once per frame
    void Update()
	{
		//check for release of LMB
		if (Input.GetButtonUp("Fire1"))
		{
			SpawnBullet();
		}
	}

	void SpawnBullet()
	{
		//instantiate the bulletPrefab
		GameObject bullet	= Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
		//access the rigidbody component of the bullet
		Rigidbody rb		= bullet.GetComponent<Rigidbody>();
		//apply force to the bullet
		rb.AddRelativeForce(shootingForce);
		//destroy the bullet after some delay
		Destroy(bullet, destroyDelay);
		//play muzzle flash particle system
		muzzleFlash.Play();
	}

}
