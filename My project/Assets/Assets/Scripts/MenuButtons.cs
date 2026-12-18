using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject main;
    [SerializeField] private GameObject settings;
    [SerializeField] private GameObject credits;

    public void SwapScene(int index)
    {
        SceneManager.LoadScene(index);
    }
    
    public void TogglePage(GameObject to)
    {
        main.SetActive(false);
        settings.SetActive(false);
        credits.SetActive(false);

        to.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("quit game");
        Application.Quit();
    }
}
