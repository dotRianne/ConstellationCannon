using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] private ToggleViewmode toggleView;
    [SerializeField] private GameManager gameManager;

    [SerializeField] private GameObject nightSky;
    [SerializeField] private GameObject cannonStart;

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
            nightSky.transform.position = cannonStart.transform.position;
            toggleView.SwapViewmode();
        }

        else if(this.tag == "candycane")
        {
            gameManager.AddCandycane(4);
            Destroy(gameObject);
        }
    }

}
