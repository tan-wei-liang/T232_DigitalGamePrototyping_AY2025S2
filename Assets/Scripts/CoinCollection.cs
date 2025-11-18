using Unity.VisualScripting;
using UnityEngine;

public class CoinCollection : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

	private void OnTriggerEnter(Collider other)
	{
        if (other.CompareTag("Coin"))
        {
            Destroy(other.gameObject);

            //update the coins variable inside Game Manager script
            GameManager.instance.coins += 1;
        }
	}
}
