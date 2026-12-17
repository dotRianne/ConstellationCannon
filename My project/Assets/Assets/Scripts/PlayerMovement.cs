using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference interact;
    [SerializeField] private InputActionReference escape;
    [SerializeField] private InputActionReference sprint;
    [SerializeField] private InputActionReference click;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;

    [Header("Interaction")]
    [SerializeField] private float interactRange = 3f;


    private Rigidbody _rb;
    private Vector2 movement;
    private bool isPaused = false;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
    }

    private void FixedUpdate()
    {
        Vector3 move = new Vector3(movement.x, 0f, movement.y);
    }

}
