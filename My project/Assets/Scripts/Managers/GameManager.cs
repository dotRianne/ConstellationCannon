using JoeyDebugging;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public partial class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField, Tooltip("Set the amount of stars.")] 
    private int amountOfShots;
    [SerializeField, Tooltip("The current score."), ReadOnly]
    private int score = 0;
    
    [Header("Debugging")] 
    [SerializeField, Tooltip("Logs important information of this object.")]
    private bool debugLogging = false;
    [SerializeField, Tooltip("Message of the log when a star is shot.")]
    private string shootingMessage = "SHOT THAT STAR MURICA RAAAAAAAAAAAHHHHHHHHHHHH";
    [SerializeField, Tooltip("Message of the log when the score increases.")]
    private string scoreIncreaseMessage = "SCORE INCREASED TO: ";
    [SerializeField, Tooltip("Color of the script name in the log formatted in hexadecimal.")]
    private string debugColor = "#FFFFFF";
    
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
    }

    public void Shoot()
    {
        if (debugLogging)
            Debugger.Log<GameManager>(shootingMessage, debugColor);
        
        amountOfShots--;

        if (amountOfShots <= 0)
        {
            amountOfShots = 0;
            
            // Potential code for 0 shots
        }
    }

    public void AddPoint()
    {
        score++;
        
        if (debugLogging)
            Debugger.Log<GameManager>(scoreIncreaseMessage + score, debugColor);
    }
}