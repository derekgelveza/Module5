using UnityEngine;
using UnityEngine.InputSystem;

public class Moving : MonoBehaviour
{
    [SerializeField] public float forwardSpeed = 5f;
    [SerializeField] public float backwardSpeed = 3.5f;
    
    void Update()
    {
        if (Keyboard.current.dKey.isPressed)
        {
            transform.Translate(Vector3.right * forwardSpeed * Time.deltaTime);
        }
        else if (Keyboard.current.aKey.isPressed)
        {
            transform.Translate(Vector3.left * backwardSpeed * Time.deltaTime);
        }
        else if (Keyboard.current.wKey.isPressed)
        {
            transform.Translate(Vector3.up * forwardSpeed * Time.deltaTime);
        }
        else if (Keyboard.current.sKey.isPressed)
            {
            transform.Translate(Vector3.down * forwardSpeed * Time.deltaTime);
            }
    }
    
    
}
