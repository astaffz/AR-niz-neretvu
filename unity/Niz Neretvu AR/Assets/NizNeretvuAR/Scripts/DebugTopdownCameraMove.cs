using UnityEngine;
using UnityEngine.InputSystem;

public class DebugTopdownCameraMove : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] public float rotateSpeed = 90f; 

    void Update()
    {
        if (Keyboard.current == null) return;

        float turn = 0f;
        if (Keyboard.current.qKey.isPressed) turn -= 1f;
        if (Keyboard.current.eKey.isPressed) turn += 1f;

        transform.Rotate(Vector3.forward, turn * rotateSpeed * Time.deltaTime, Space.World);

        float x = 0f;
        float z = 0f;
        float y = 0f;

        if (Keyboard.current.aKey.isPressed) x -= 1f;
        if (Keyboard.current.dKey.isPressed) x += 1f;
        if (Keyboard.current.wKey.isPressed) z += 1f;
        if (Keyboard.current.sKey.isPressed) z -= 1f;

        if (Keyboard.current.numpadPlusKey.isPressed) y += 1f;
        if (Keyboard.current.numpadMinusKey.isPressed) y -= 1f;


        Vector3 move = (transform.right * x + transform.up * z + transform.forward * y).normalized * moveSpeed * Time.deltaTime;
        transform.position += move;
    }
}
