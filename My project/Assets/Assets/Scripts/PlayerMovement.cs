using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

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
    [SerializeField] private LayerMask interactLayer;
    [SerializeField] private GameObject interactionUI;
    private Interactable currentInteractable;

    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private ToggleViewmode toggleView;
    [SerializeField] private TMP_Text interactText;


    private Rigidbody _rb;
    private Vector2 movement;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if(gameManager.gameState == "roaming")
        {
            HandleMovementInput();
            HandleInteraction();
        }
        else if(gameManager.gameState == "cannon")
        {
            if (Keyboard.current.eKey.wasPressedThisFrame) toggleView.SwapViewmode();
        }
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = Vector3.zero;
        Vector3 move = new Vector3(movement.x, 0f, movement.y);
        // _rb.MovePosition(_rb.position + move * moveSpeed * Time.fixedDeltaTime);

        _rb.linearVelocity = move * moveSpeed;
    }

    private void HandleMovementInput()
    {
        movement = Vector2.zero;

        if (Keyboard.current == null) return;
        if (Keyboard.current.wKey.isPressed) movement.y += 1;
        if (Keyboard.current.sKey.isPressed) movement.y -= 1;
        if (Keyboard.current.aKey.isPressed) movement.x -= 1;
        if (Keyboard.current.dKey.isPressed) movement.x += 1;

        movement = Vector2.ClampMagnitude(movement, 1f);
    }

    private void HandleInteraction()
    {
        if (Keyboard.current == null) return;
        else {
            Collider[] colliders = Physics.OverlapSphere(transform.position, interactRange, interactLayer);

            currentInteractable = null;

            float closestDistance = Mathf.Infinity;

            foreach(Collider col in colliders)
            {
                Interactable interactable = col.GetComponent<Interactable>();

                if (interactable != null)
                {
                    float distance = Vector3.Distance(transform.position, col.transform.position);

                    if(distance < closestDistance)
                    {
                        closestDistance = distance;
                        currentInteractable = interactable;
                        if (currentInteractable.tag == "pickup" && interactText.text != "Interact with star?") interactText.SetText("Interact with star?");
                        if (currentInteractable.tag == "cannon" && interactText.text != "Enter cannon?") interactText.SetText("Enter cannon?");
                        if (currentInteractable.tag == "candycane" && interactText.text != "Collect candycane?") interactText.SetText("Collect candycane?");
                    }
                }
            }

            if (interactionUI != null) interactionUI.SetActive(currentInteractable != null);

            if (Keyboard.current.eKey.wasPressedThisFrame && currentInteractable != null) currentInteractable.Interact();
        }
    }
}
