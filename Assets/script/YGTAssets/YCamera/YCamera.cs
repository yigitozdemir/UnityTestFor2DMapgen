using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.InputSystem;

public class YCamera : MonoBehaviour
{
    public float cameraSpeed = 1f;
    public float zoomSpeed = 1f;

    public float maxZoomFov = 21;
    public float minZoomFov = 2f;  

    private InputAction navigateAction;
    private InputAction zoomAction;

#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
    private Camera camera;
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        navigateAction = InputSystem.actions.FindAction("Navigate", true);
        zoomAction = InputSystem.actions.FindAction("Zoom", true);

        camera = GetComponent<Camera>();
        Assert.IsNotNull(camera, "Camera can not be null");
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 navigateValue = navigateAction.ReadValue<Vector2>();

        if (navigateAction.IsPressed())
        {
            /*
            Debug.Log("Map navigation");
            Debug.Log("With Key: " + navigate.activeControl.displayName);
            */
            //Debug.Log(navigateValue);

            transform.position = new Vector3(
                cameraSpeed * Time.deltaTime * navigateValue.x + transform.position.x,
                cameraSpeed * Time.deltaTime * navigateValue.y + transform.position.y,
                transform.position.z
            );
        }

        if (zoomAction.IsPressed())
        {
            //Debug.Log("Current zoom: " + camera.orthographicSize);
            if (zoomAction.activeControl.displayName.Equals("Q"))
            {
                camera.orthographicSize -= (zoomSpeed * Time.deltaTime);
                if (camera.orthographicSize < minZoomFov)
                {
                    camera.orthographicSize = minZoomFov;
                }
                //Debug.Log("Zoom Out");
            }
            if (zoomAction.activeControl.displayName.Equals("E"))
            {
                camera.orthographicSize += (zoomSpeed * Time.deltaTime);
                if (camera.orthographicSize > maxZoomFov)
                {
                    camera.orthographicSize = maxZoomFov;
                }
                //Debug.Log("Zoom In");
            }
            //Debug.Log("zoom in progress");
        }
        
    }
}
