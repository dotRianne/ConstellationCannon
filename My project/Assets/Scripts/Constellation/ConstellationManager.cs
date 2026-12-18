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

    [Header("Disableable objects")]
    [SerializeField] private GameObject disableObject1;
    [SerializeField] private GameObject disableObject2;
    [SerializeField] private GameObject disableObject3;

    [Header("Enableable objects")]
    [SerializeField] private GameObject enableObject1;
    [SerializeField] private GameObject enableObject2;
    [SerializeField] private GameObject enableObject3;

    [Header("All Constellations!")]
    [SerializeField] private bool con1 = false;
    [SerializeField] private GameObject con2;
    [SerializeField] private GameObject con3;
    [SerializeField] private GameObject con4;
    [SerializeField] private GameObject con5;
    [SerializeField] private GameObject con6;
    [SerializeField] private GameObject con7;
    [SerializeField] private GameObject con8;
    [SerializeField] private GameObject con9;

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
    
    private void Awake()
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
        Debug.Log("Constellation status: " + _constellationCompletionDict);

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

        if (disableObject1 != null) disableObject1.SetActive(false);
        if (disableObject2 != null) disableObject2.SetActive(false);
        if (disableObject3 != null) disableObject3.SetActive(false);

        if (enableObject1 != null) enableObject1.SetActive(true);
        if (enableObject2 != null) enableObject2.SetActive(true);
        if (enableObject3 != null) enableObject3.SetActive(true);

        if (con1)
        {
            con2.SetActive(true); con3.SetActive(true); con4.SetActive(true);
            con5.SetActive(true); con6.SetActive(true); con7.SetActive(true);
            con8.SetActive(true); con9.SetActive(true);
        }
    }
}
