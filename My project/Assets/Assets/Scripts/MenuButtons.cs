using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject main;
    [SerializeField] private GameObject settings;
    [SerializeField] private GameObject credits;
    [SerializeField] private AudioClip clickSound;

    private AudioSource _ac;

    void Start()
    {
        _ac = GetComponent<AudioSource>();
        _ac.clip = clickSound;
    }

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
        _ac.Play();
    }

    public void QuitGame()
    {
        Debug.Log("quit game");
        Application.Quit();
    }
}
