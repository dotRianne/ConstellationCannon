using UnityEngine;

public class EndOfTheGame : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager _gm;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject endGO;
    [SerializeField] private GameObject cannonView;
    [SerializeField] private GameObject[] candyCanesAtEnd;

    public void Finish()
    {
        player.SetActive(false);
        cannonView.SetActive(false);

        for (int i = 0; i < _gm.candyCount; i++)
        {
            if(candyCanesAtEnd.Length > _gm.candyCount)
                candyCanesAtEnd[i].SetActive(true);
        }

        endGO.SetActive(true);
    }

}
