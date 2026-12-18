using JoeyDebugging;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(Button), typeof(Image))]
public class StarButton : MonoBehaviour
{
    [Header("Image")] 
    [SerializeField, Tooltip("The image that gets displayed when the button is pressed.")]
    private Sprite shotStarImage;
    
    [Header("Colors")] 
    [SerializeField, Tooltip("Enable to update the image color during play mode.")]
    private bool updateImageColor = false;
    [SerializeField, Tooltip("The color that the image displays at the start.")]
    private Color defaultColor = new Color(1, 1, 1, 1);
    [SerializeField, Tooltip("The color that the image displays when pressed.")]
    private Color pressedColor = new Color(1, 0, 0, 1);

    [Header("Debugging")] 
    [SerializeField, Tooltip("Logs important information of this object.")]
    private bool debugLogging = false;
    [SerializeField, Tooltip("Message of the log when the button is pressed.")]
    private string buttonPressedMessage = "Button Pressed.";
    [SerializeField, Tooltip("Color of the script name in the log formatted in hexadecimal.")]
    private string debugColor = "#FFFFFF";
    
    private Button _button;
    private Image _image;

    [Header("Settings")]
    [SerializeField] private bool startDone;

    private ConstellationManager _cm;

    private void Start()
    {
        _button = GetComponent<Button>();
        _image = GetComponent<Image>();

        _button.onClick.AddListener(OnStarPressed);

        if (updateImageColor) _image.color = defaultColor;

        if (startDone) StartCoroutine(DelayedPressed());
    }
    private IEnumerator DelayedPressed()
    {
        yield return new WaitForSeconds(0.1f);

        if (startDone) OnStarPressed();
    }

    private void OnStarPressed()
    {
        // Updates the GameManager on the shot made.
        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.AmountOfShots <= 0) return;

            if(!startDone) GameManager.Instance.Shoot();
        }
        
        // Ensure that the same star cannot be shot.
        _button.interactable = false;
        
        // Lets the constellation manager know this star has been shot.
        if (_cm != null) _cm.StarShot(this);
        
        // Updates the color of the image.
        if (updateImageColor)
            _image.color = pressedColor;

        if (shotStarImage != null)
            _image.sprite = shotStarImage;

        // Logs the star being shot.
        if (debugLogging)
            Debugger.Log<StarButton>(buttonPressedMessage, debugColor);
    }

    public void AssignConstellationManager(ConstellationManager cm)
    {
        _cm = cm;
    }
}
