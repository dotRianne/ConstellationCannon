using UnityEngine;
using UnityEngine.InputSystem;
using JoeyDebugging;

public class ToggleViewmode : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private GameObject cannonView;
    [SerializeField] private GameObject gameUI;
    [SerializeField] private GameManager gameManager;

    public void SwapViewmode()
    {
        if(gameManager.gameState == "roaming")
        {
            gameManager.gameState = "cannon";
            gameUI.SetActive(false);
            cannonView.SetActive(true);
        }
        else if(gameManager.gameState == "cannon")
        {
            gameManager.gameState = "roaming";
            gameUI.SetActive(true);
            cannonView.SetActive(false);
        }
    }

}
