using UnityEngine;

public class Interactable : MonoBehaviour
{
    public virtual void Interact()
    {
        Debug.Log("Interacted with: " + name);

        // Interaction logic -> Adding bullet

        Destroy(gameObject);
    }

}
