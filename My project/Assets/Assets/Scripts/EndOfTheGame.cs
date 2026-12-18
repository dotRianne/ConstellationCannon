using UnityEngine;

public class EndOfTheGame : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject endGO;
    [SerializeField] private GameObject cannonView;

    public void Finish()
    {
        player.SetActive(false);
        cannonView.SetActive(false);
        endGO.SetActive(true);
    }

}
