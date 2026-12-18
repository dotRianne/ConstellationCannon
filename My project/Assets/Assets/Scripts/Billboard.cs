using UnityEngine;

public class Billboard : MonoBehaviour
{

    private Camera mainCam;

    private void Start()
    {
        mainCam = Camera.main;
    }

    private void LateUpdate()
    {
        if (mainCam == null) return;
        Vector3 dir = mainCam.transform.position - transform.position;

        dir.y = 0f;

        if (dir.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(dir);
    }
}
