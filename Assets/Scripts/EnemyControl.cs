using System.Collections.Generic;
using UnityEngine;

public class EnemyControl : MonoBehaviour
{
    [SerializeField]
    GameObject enemyObj         = null;
    [SerializeField]
    float moveSpeed             = 5.0f;
    // Using List instead of Array
    [SerializeField]
    List<Transform> waypoints   = new();

    // Serialized for visibility in inspector, can remove in future
    [SerializeField]
    int waypointIndex           = 0;
    [SerializeField]
    float waypointDistanceThreshold = 0.2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
	{
        TrySwitchWaypoint();
        MoveEnemyObj();
	}

    void TrySwitchWaypoint()
    {
		// Check if the enemy is near the current waypoint
		float dist = Vector3.Distance(enemyObj.transform.position, waypoints[waypointIndex].position);

		if (dist < waypointDistanceThreshold)
		{
			// If not the last waypoint, move to the next one
			if (waypointIndex < waypoints.Count - 1)
				waypointIndex += 1;
			else
				waypointIndex = 0;  // Loop back to the first waypoint
		}
	}

	void MoveEnemyObj()
    {
		//turn the enemy towards the target waypoint and move it forward
		enemyObj.transform.LookAt(waypoints[waypointIndex]);
		enemyObj.transform.Translate(0f, 0f, moveSpeed * Time.deltaTime);
	}
}
