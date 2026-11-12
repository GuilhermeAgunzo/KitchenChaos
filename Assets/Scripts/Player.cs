using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 7f;

    private void Update()
    {
        Vector2 inputVector = new Vector2(0, 0);

        if (Keyboard.current.wKey.IsPressed())
        {
            inputVector.y = +1;
        }
        if (Keyboard.current.sKey.IsPressed())
        {
            inputVector.y = -1;
        }
        if (Keyboard.current.aKey.IsPressed())
        {
            inputVector.x = -1;
        }
        if (Keyboard.current.dKey.IsPressed())
        {
            inputVector.x = +1;
        }

        Vector3 moveDir = new Vector3(inputVector.normalized.x, 0f, inputVector.normalized.y);
        transform.position += moveDir * (moveSpeed * Time.deltaTime);

        float rotateSpeed = 10f;
        transform.forward = Vector3.Slerp(transform.forward, moveDir, Time.deltaTime * rotateSpeed);
    }
}
