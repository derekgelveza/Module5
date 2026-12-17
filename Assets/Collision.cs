using Unity.VisualScripting;
using UnityEngine;

public class Collision : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Can't move this");
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Hello!");
    }
}
