using UnityEngine;
using UnityEngine.InputSystem;

public class FishingLineController : MonoBehaviour
{
    public Transform rodTip;
    public float minY = -6f;
    public float maxY = 0f;

    void Update()
    {
        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);

        float clampedY = Mathf.Clamp(mouseWorldPosition.y, minY, maxY);

        transform.position = new Vector3(
            rodTip.position.x,
            clampedY,
            transform.position.z
        );
    }
}