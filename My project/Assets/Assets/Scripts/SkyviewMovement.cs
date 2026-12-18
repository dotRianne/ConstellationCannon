using UnityEngine;
using UnityEngine.InputSystem;

public class SkyviewMovement : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private RectTransform nightSky;
    [SerializeField] private RectTransform viewport;

    [Header("Movement")]
    [SerializeField] private float dragSensitivity = 1f;

    private Vector2 lastMousePosition;
    private bool isDragging;

    private void Update()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            isDragging = true;
            lastMousePosition = Mouse.current.position.ReadValue();
        }
        if (Mouse.current.rightButton.wasReleasedThisFrame) isDragging = false;

        if(isDragging && Mouse.current.rightButton.isPressed)
        {
            Vector2 currentMousePosition = Mouse.current.position.ReadValue();
            Vector2 mouseDelta = currentMousePosition - lastMousePosition;
            Vector2 newPosition = nightSky.anchoredPosition + mouseDelta * dragSensitivity;

            nightSky.anchoredPosition = ClampPosition(newPosition);

            lastMousePosition = currentMousePosition;
        }
    }

    private Vector2 ClampPosition(Vector2 position)
    {

        float maxX = (nightSky.rect.size.x - viewport.rect.size.x) / 2f;
        float maxY = (nightSky.rect.size.y - viewport.rect.size.y) / 2f;

        position.x = Mathf.Clamp(position.x, -maxX, maxX);
        position.y = Mathf.Clamp(position.y, -maxY, maxY);

        return position;
    }
}
