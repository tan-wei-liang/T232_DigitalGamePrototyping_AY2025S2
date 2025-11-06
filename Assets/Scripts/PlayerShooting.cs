using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
	[SerializeField]
	float shootPower		= 1000.0f;
	[SerializeField]
	GameObject bulletPrefab	= null;
	[SerializeField]
	Transform spawnPos		= null;
	[SerializeField]
	float minShootPower		= 300.0f;
	[SerializeField]
	float maxShootPower		= 3000.0f;
	[SerializeField]
	float deltaShootPower	= 500.0f;


	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
	{
		//Pressing the Left Mouse Button
		if (Input.GetButtonDown("Fire1"))
		{
			shootPower	= minShootPower; //set the minimum shooting power
		}

		//Holding the Left Mouse Button
		if (Input.GetButton("Fire1"))
		{
			shootPower	+= deltaShootPower * Time.deltaTime; //increase shooting power
			shootPower	= Mathf.Clamp(shootPower, minShootPower, maxShootPower); //limit the value
		}

		//Release Left Mouse Button
		if (Input.GetButtonUp("Fire1"))
		{
			//Spawn a new bullet at the spawn position and camera direction
			GameObject bullet	= Instantiate(bulletPrefab, spawnPos.position, Camera.main.transform.rotation);

			//Get the Rigidbody and apply force
			Rigidbody rb		= bullet.GetComponent<Rigidbody>();
			rb.AddRelativeForce(0f, 300f, shootPower);
		}
	}

}
