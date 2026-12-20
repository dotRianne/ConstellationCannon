using UnityEngine;

public class Billboarding : MonoBehaviour
{
    private Camera _cam;
    private BoxCollider _coll;
    
    void Start()
    {
        _cam = Camera.main;
        _coll = GetComponentInChildren<BoxCollider>();

        UpdateBillboarding();
    }

    public void UpdateBillboarding()
    {
        transform.eulerAngles = _cam.transform.eulerAngles;
        if (_coll != null) _coll.transform.eulerAngles = new Vector3(0, _cam.transform.eulerAngles.y, 0);
    }
}
