using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemyControl : MonoBehaviour
{
    [SerializeField]
    GameObject enemyObj         = null;
    [SerializeField]
    float moveSpeed             = 5.0f;
    // Using List instead of Array
    [SerializeField]
    List<Waypoint> waypoints    = new();

    [SerializeField]
	Waypoint currentWaypoint    = null;
	[SerializeField]
    float waypointDistanceThreshold = 0.2f;
	[SerializeField]
	TMP_Text currentIndexText	= null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
		currentWaypoint = waypoints[0];
		UpdateWaypointIndexText();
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
		float dist = Vector3.Distance(enemyObj.transform.position, currentWaypoint.transform.position);

		if (dist < waypointDistanceThreshold)
		{
			currentWaypoint = currentWaypoint.GetRandomNextWaypoint();
			UpdateWaypointIndexText();
		}
	}

	void MoveEnemyObj()
    {
		//turn the enemy towards the target waypoint and move it forward
		enemyObj.transform.LookAt(currentWaypoint.transform);
		enemyObj.transform.Translate(0f, 0f, moveSpeed * Time.deltaTime);
	}

	void UpdateWaypointIndexText()
	{
		currentIndexText.text = currentWaypoint.GetIndexString();
	}
}
