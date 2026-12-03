using UnityEngine;

public class RoomPoint : MonoBehaviour
{
    public Transform hangoutSpot;
    public string roomType;

    void Start()
    {
        if (WaypointManager.Instance != null && hangoutSpot != null)
        {
            WaypointManager.Instance.AddRoomPoint(hangoutSpot);

            Debug.Log("Room registered! Total rooms: " + WaypointManager.Instance.roomWaypoints.Count);
        }
        else
        {
            Debug.LogError("RoomPoint failed! Manager exists: " + (WaypointManager.Instance != null) + " Spot exists: " + (hangoutSpot != null));
        }
    }

    
    void OnDestroy()
    {
        if (WaypointManager.Instance != null && hangoutSpot != null)
        {
            WaypointManager.Instance.roomWaypoints.Remove(hangoutSpot);
            Debug.Log("Room removed! Total rooms remaining: " + WaypointManager.Instance.roomWaypoints.Count);
        }
    }
}

// registers rooms placed