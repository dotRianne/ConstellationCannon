using UnityEngine;
using UnityEngine.InputSystem;
using JoeyDebugging;

public class ToggleViewmode : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private GameObject cannonView;

    [ReadOnly, SerializeField] private string gameState;

    private void SwapViewmode()
    {
        if(gameState == "roaming")
        {
            gameState = "cannon";
            cannonView.SetActive(true);
        }
        else if(gameState == "cannon")
        {
            gameState = "roaming";
            cannonView.SetActive(false);
        }
    }

}
