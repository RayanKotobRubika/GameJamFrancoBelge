using System.Collections;
using UnityEngine;

public class CameraLogic : MonoBehaviour
{
    public static CameraLogic CameraManager;
    public AnimationCurve SpeedTransition;

    private Camera MainCamera;
    private void Awake()
    {
        if (CameraManager != null) {Destroy(gameObject);}
        CameraManager = this;
        MainCamera = gameObject.GetComponent<Camera>();
    }


    public void Zoom(float Timing, float YOffset)
    {
        StartCoroutine(ZoomTransition(Timing, YOffset));
    }

    private IEnumerator ZoomTransition(float Timing, float YOffset)
    {
        float timer = 0;
        Vector3 cameraPos = MainCamera.transform.position;
        while (timer < Timing)
        {
            yield return null;
            timer += Time.deltaTime;
            MainCamera.transform.position = new Vector3(cameraPos.x, SpeedTransition.Evaluate(timer/Timing) * YOffset + cameraPos.y, cameraPos.z);
        }
    }
}