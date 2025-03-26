using System.Collections;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CameraLogic : MonoBehaviour
{
    public static CameraLogic CameraManager;
    public AnimationCurve SpeedTransition;
    public float Timing;

    private Camera MainCamera;
    private void Awake()
    {
        if (CameraManager != null) {Destroy(gameObject);}
        CameraManager = this;
        MainCamera = gameObject.GetComponent<Camera>();

    }

    public void CameraTransition(Transform Target)
    {
        StartCoroutine(ZoomTransition(Timing, Target));
    }

    public void SetCamera(Transform Target)
    {
        MainCamera.transform.position = Target.position;
        MainCamera.transform.rotation = Target.rotation;
    }

    private IEnumerator ZoomTransition(float Timing, Transform Target)
    {
        float timer = 0;
        Vector3 cameraPos = MainCamera.transform.position;
        Quaternion CameraStartRotation = MainCamera.transform.rotation;
        while (timer < Timing)
        {
            yield return null;
            timer += Time.deltaTime;
            float Alpha = SpeedTransition.Evaluate(timer / Timing);
            MainCamera.transform.position = Vector3.Lerp(cameraPos, Target.position, Alpha);
            MainCamera.transform.rotation = Quaternion.Lerp(CameraStartRotation, Target.rotation, Alpha);
        }
    }
}