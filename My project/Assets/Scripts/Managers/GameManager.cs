using JoeyDebugging;
using UnityEngine;
using UnityEngine.Audio;
using Unity.Scripting.LifecycleManagement;
using TMPro;

[AutoStaticsCleanup]
public partial class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField, Tooltip("Set the amount of stars.")] 
    private int amountOfShots;
    [SerializeField, Tooltip("Set the amount of constellations.")]
    private int totalConstellations = 10;
    [SerializeField, Tooltip("The current score."), ReadOnly]
    private int score = 0;
    [Tooltip("State of the game.")]
    public string gameState = "roaming"; // roaming = free mode || cannon = cannonmode || paused = paused || ended = game over
    public int candyCount = 0;

    [Header("Debugging")] 
    [SerializeField, Tooltip("Logs important information of this object.")]
    private bool debugLogging = false;
    [SerializeField, Tooltip("Message of the log when a star is shot.")]
    private string shootingMessage = "SHOT THAT STAR MURICA RAAAAAAAAAAAHHHHHHHHHHHH";
    [SerializeField, Tooltip("Message of the log when the score increases.")]
    private string scoreIncreaseMessage = "SCORE INCREASED TO: ";
    [SerializeField, Tooltip("Color of the script name in the log formatted in hexadecimal.")]
    private string debugColor = "#FFFFFF";

    [Header("References")]
    [SerializeField] private TMP_Text bulletText;
    [SerializeField] private EndOfTheGame endScript;
    [SerializeField] private AudioClip shotSound;
    [SerializeField] private AudioClip pickupSound;
    
    public static GameManager Instance { get; private set; }

    public int AmountOfShots => amountOfShots;
    private AudioSource _ac;
    
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        _ac = GetComponent<AudioSource>();
        bulletText.SetText("Stars: " + amountOfShots.ToString());
    }

    public void Shoot()
    {
        if (debugLogging)
            Debugger.Log<GameManager>(shootingMessage, debugColor);
        
        amountOfShots--;
        _ac.clip = shotSound;
        _ac.Play();
        bulletText.SetText("Stars: " + amountOfShots.ToString());

        if (amountOfShots <= 0)
        {
            amountOfShots = 0;
            
            // Potential code for 0 shots
        }
    }

    public void AddCandycane(int count)
    {
        candyCount += count;
    }

    public void AddBullet(int count)
    {
        amountOfShots += count;
        _ac.clip = pickupSound;
        _ac.Play();
        bulletText.SetText("Stars: " + amountOfShots.ToString());
    }

    public void AddPoint()
    {
        score++;
        
        if (debugLogging)
            Debugger.Log<GameManager>(scoreIncreaseMessage + score, debugColor);

        if (score >= totalConstellations && endScript != null) EndGame();
    }

    private void EndGame()
    {
        gameState = "ended";
        endScript.Finish();
    }
}