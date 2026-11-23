using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 10.0f;
    [SerializeField] private float rotateClamp = 60.0f;
    private float rotateInput;
    private float startRotation;

    private void Start()
    {
        startRotation = transform.eulerAngles.y;
    }

    private void Update()
    {
        transform.Rotate(new Vector3(0, 1, 0) * (rotateSpeed * rotateInput) * Time.deltaTime);

        // clamp
        // Vector3 euler = transform.eulerAngles;
        // euler.y = Mathf.Clamp(euler.y, -rotateClamp, rotateClamp);
        // transform.eulerAngles = euler;
        Quaternion rotation = transform.rotation;
        Vector3 euler = rotation.eulerAngles;
        euler.y = Mathf.Clamp(euler.y, startRotation - rotateClamp, startRotation + rotateClamp);
        rotation.eulerAngles = euler;
        transform.rotation = rotation;
        Debug.Log($"rotation: ${rotation}, euler: ${euler}");
    }

    public void Look(InputAction.CallbackContext context)
    {
        rotateInput = context.ReadValue<float>();
    }
}
