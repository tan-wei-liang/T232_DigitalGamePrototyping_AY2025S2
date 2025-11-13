using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class Waypoint : MonoBehaviour
{
    [SerializeField]
    List<Waypoint> nextWaypoints    = new();
    [SerializeField]
    int index                       = 0;
    [SerializeField]
    TMP_Text text                   = null;

	private void Start()
	{
		text.text = index.ToString();
	}

	public Waypoint GetRandomNextWaypoint()
    {
        if(nextWaypoints.Count == 0)
        {
            return null;
        }

        int randIndex = Random.Range(0, nextWaypoints.Count);
        return nextWaypoints[randIndex];
    }

    public string GetIndexString()
    {
        return index.ToString();
    }
}
