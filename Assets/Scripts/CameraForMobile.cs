using UnityEngine;

public class CameraForMobile : MonoBehaviour
{
    [Header("Pan Settings")]
    public float panSpeed = 0.5f;

    [Header("Zoom Settings")]
    // Camera variables 
    public float zoomSpeed = 10f;
    public float minZoom = 5f;
    public float maxZoom = 20f;

    private Vector3 dragOrigin;

    void Update()
    {
        HandlePan();
        HandleZoom();
    }

    void HandlePan()
    {
      
        if (Input.GetMouseButtonDown(0))
        {
            dragOrigin = Input.mousePosition;
            return;
        }

       
        if (Input.GetMouseButton(0))
        {
            // doesn't move the camera while player is accessing ui menus.
            if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()) return;

          
            Vector3 pos = Camera.main.ScreenToViewportPoint(Input.mousePosition - dragOrigin);

           
            Vector3 move = new Vector3(pos.x * panSpeed, 0, pos.y * panSpeed);

            // Move the camera
            transform.Translate(-move, Space.World);

          
            dragOrigin = Input.mousePosition;
        }
    }

    void HandleZoom()
    {
        // Gets the scroll wheel input so player can zoom in and out.
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0)
        {
            
            float newY = transform.position.y - (scroll * zoomSpeed);

            
            newY = Mathf.Clamp(newY, minZoom, maxZoom);

            
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }
    }
}