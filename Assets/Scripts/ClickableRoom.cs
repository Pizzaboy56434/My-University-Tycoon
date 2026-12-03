using UnityEngine;

public class ClickableRoom : MonoBehaviour
{
    public string roomType;
    public Vector3 plotPosition;
    public Quaternion plotRotation;
    public GameObject plotPrefab;

    void OnMouseDown()
    {
        if (RoomManager.Instance != null)
        {
            RoomManager.Instance.SelectRoom(gameObject);
        }
    }

   
    public void DestroyAndRespawnPlot()
    {
        // 1. This line will spawn the plot instantly after removing the room off the campus 
        if (plotPrefab != null)
        {
            Instantiate(plotPrefab, plotPosition, plotRotation);
        }

        // 2. Destroys the room
        Destroy(gameObject);
    }
}