using JoeyDebugging;
using UnityEngine;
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
    
    public static GameManager Instance { get; private set; }

    public int AmountOfShots => amountOfShots;
    
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        bulletText.SetText("Stars: " + amountOfShots.ToString());
    }

    public void Shoot()
    {
        if (debugLogging)
            Debugger.Log<GameManager>(shootingMessage, debugColor);
        
        amountOfShots--;
        bulletText.SetText("Stars: " + amountOfShots.ToString());

        if (amountOfShots <= 0)
        {
            amountOfShots = 0;
            
            // Potential code for 0 shots
        }
    }

    public void AddBullet(int count)
    {
        amountOfShots += count;
        bulletText.SetText("Stars: " + amountOfShots.ToString());
    }

    public void AddPoint()
    {
        score++;
        
        if (debugLogging)
            Debugger.Log<GameManager>(scoreIncreaseMessage + score, debugColor);

        if (score >= totalConstellations && endScript != null) EndGame();

        switch (score)
        {
            case 1:
                RenderSettings.ambientLight = new Color(0.05f, 0.05f, 0.05f, 0f);
                break;
            case 2:
                RenderSettings.ambientLight = new Color(0.1f, 0.1f, 0.1f, 0f);
                break;
            case 3:
                RenderSettings.ambientLight = new Color(0.15f, 0.15f, 0.15f, 0f);
                break;
            case 4:
                RenderSettings.ambientLight = new Color(0.2f, 0.2f, 0.2f, 0f);
                break;
            case 5:
                RenderSettings.ambientLight = new Color(0.25f, 0.25f, 0.25f, 0f);
                break;
            case 6:
                RenderSettings.ambientLight = new Color(0.3f, 0.3f, 0.3f, 0f);
                break;
            case 7:
                RenderSettings.ambientLight = new Color(0.35f, 0.35f, 0.35f, 0f);
                break;
            case 8:
                RenderSettings.ambientLight = new Color(0.4f, 0.4f, 0.4f, 0f);
                break;
            default:
                RenderSettings.ambientLight = new Color(0f, 0f, 0f, 0f);
                break;
        }
    }

    private void EndGame()
    {
        gameState = "ended";
        endScript.Finish();
    }
}