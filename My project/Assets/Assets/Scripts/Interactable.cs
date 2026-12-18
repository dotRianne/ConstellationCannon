using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] private ToggleViewmode toggleView;
    [SerializeField] private GameManager gameManager;

    public virtual void Interact()
    {
        Debug.Log("Interacted with: " + name);

        // Interaction logic -> Adding bullet

        if(this.tag == "pickup")
        {
            gameManager.AddBullet(1);
            Destroy(gameObject);
        }

        else if(this.tag == "cannon")
        {
            toggleView.SwapViewmode();
        }
    }

}
