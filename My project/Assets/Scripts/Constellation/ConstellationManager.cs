using System;
using System.Collections.Generic;
using JoeyDebugging;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class ConstellationManager : MonoBehaviour
{
    [Header("Constellation Settings")] 
    [SerializeField, Tooltip("The image that gets displayed when the constellation is completed.")]
    private Sprite completedConstellationImage = null;
    [SerializeField, Tooltip("House linked to the unlit constellation.")]
    private GameObject houseOff;
    [SerializeField, Tooltip("House linked to the lit constellation.")]
    private GameObject houseOn;

    [Header("System Backend")]
    [SerializeField, Tooltip("All of the stars"), ReadOnly]
    private List<StarButton> starButtons;
    [SerializeField, Tooltip("This will be true if all assigned stars are shot."), ReadOnly]
    private bool constellationComplete = false;
    
    [Header("Debugging")] 
    [SerializeField, Tooltip("Logs important information of this object.")]
    private bool debugLogging = false;
    [SerializeField, Tooltip("Message of the log when the constellation is completed.")]
    private string constellationCompletedMessage = "CONSTELLATION COMPLETED.";
    [SerializeField, Tooltip("Color of the script name in the log formatted in hexadecimal.")]
    private string debugColor = "#FFFFFF";

    private Dictionary<StarButton, bool> _constellationCompletionDict = new Dictionary<StarButton, bool>();
    private Image _image;
    
    private void Start()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).TryGetComponent(out StarButton starButton))
            {
                starButtons.Add(starButton);
                starButton.AssignConstellationManager(this);
                _constellationCompletionDict.Add(starButton, false);
            }
        }
        
        _image = GetComponent<Image>();
    }

    public void StarShot(StarButton starButton)
    {
        if (constellationComplete) return;
        
        _constellationCompletionDict[starButton] = true;

        constellationComplete = !_constellationCompletionDict.ContainsValue(false);
        
        if (constellationComplete)
        {
            OnConstellationCompleted();
        }
    }

    private void OnConstellationCompleted()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.AddPoint();
        
        if (debugLogging)
            Debugger.Log<ConstellationManager>(constellationCompletedMessage, debugColor);
        
        if (completedConstellationImage != null)
            _image.sprite = completedConstellationImage;

        // Add additional code when a constellation is completed.
        houseOff.SetActive(false);
        houseOn.SetActive(true);
    }
}
