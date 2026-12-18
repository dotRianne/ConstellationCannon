using UnityEngine;

public class Billboarding : MonoBehaviour
{
    private Camera _cam;
    
    void Start()
    {
        _cam = Camera.main;
        
        UpdateBillboarding();
    }

    public void UpdateBillboarding()
    {
        transform.eulerAngles = _cam.transform.eulerAngles;
    }
}
