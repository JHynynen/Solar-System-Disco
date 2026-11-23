using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum InteractMode
{
    None = 0,
    Dwell,
    Twist,
    Press, //added
    Hold //added
}

public class CameraInteract : MonoBehaviour
{
    [SerializeField] InteractMode defaultInteractionMode = InteractMode.Twist;
    [SerializeField] float defaultDwellTimer = 1.5f;
    [SerializeField] float defaultTwistMultiplier = 6f;
    [SerializeField] float maxInteractDistance = 30f;
    [SerializeField] float playerHeight = 1.7f;
    [SerializeField] LayerMask interactLayer = ~0;
    [SerializeField] GameObject dwellCircle;
    [SerializeField] GameObject twistCrosshair;
    [SerializeField] GameObject reticle;
    [SerializeField] Material otherCrosshair;
    [SerializeField] Transform player;
    static CameraInteract instance;
    public static Interactive selected = null;
    static RaycastHit hit;
    InteractMode lastMode = InteractMode.Twist;
    public static float dwellTimer = 1.5f;
    public static float twistMultiplier = 6f;
    float timer = 0;
    float startAngle = 0;
    int twistVisual = 0;
    bool rollReset = true;

    gazeable latestGazed;
    UnityEvent gazeEntered;
    UnityEvent gazeExited;

    public static RaycastHit GetLatestHit() { return hit; }
    public static Transform GetPlayerTransform()
    {
        return instance.player ? instance.player : Camera.main.transform.parent;
    }
    public static float GetPlayerHeight() {  return instance.playerHeight; }

    private void Start()
    {
        instance = this;
        gazeEntered = new UnityEvent();
        gazeExited = new UnityEvent();
    }

    void Update()
    {
        if (Physics.Raycast(transform.position, transform.forward, out hit, maxInteractDistance, interactLayer) && (hit.transform.GetComponent<Interactive>() || hit.transform.GetComponent<gazeable>()))
        {
            if (hit.transform.GetComponent<Interactive>() && (!selected || hit.transform.gameObject != selected.gameObject))
            {
                selected = hit.transform.GetComponent<Interactive>();
                lastMode = selected.interactModeOverride;
                dwellTimer = selected.dwellTimerOverride;
                twistMultiplier = selected.twistMultiplierOverride;
                if(lastMode == InteractMode.None)
                    lastMode = defaultInteractionMode;
                if(dwellTimer <= 0)
                    dwellTimer = defaultDwellTimer;
                if(twistMultiplier <= 0)
                    twistMultiplier = defaultTwistMultiplier;
                timer = Time.time;
                startAngle = transform.rotation.eulerAngles.z > 180 ? transform.rotation.eulerAngles.z - 360 : transform.rotation.eulerAngles.z;
            }
            else if (hit.transform.GetComponent<gazeable>() && (!latestGazed || hit.transform.gameObject != latestGazed.gameObject)){
                latestGazed = hit.transform.gameObject.GetComponent<gazeable>();
                gazeEntered.AddListener(latestGazed.OnGazeEnter);
                gazeExited.AddListener(latestGazed.OnGazeExit);
                gazeEntered.Invoke();
                Debug.Log("Gaze entered");
            }
        }
        else if (selected)
        {
            selected = null;
        }
        else if (latestGazed){
            Debug.Log("Gaze exited");
            gazeExited.Invoke();
            latestGazed = null;
        }

        reticle.SetActive(selected && lastMode == InteractMode.Dwell);

        dwellCircle.SetActive(selected && lastMode == InteractMode.Dwell && Time.time - timer < dwellTimer);
        if(selected && lastMode == InteractMode.Dwell)
        {
            if(Time.time-timer > dwellTimer && timer > 0)
            {
                selected.SendMessage("Interact");
                timer = 0;
            }
            dwellCircle.GetComponent<Renderer>().sharedMaterial.SetFloat("_Cutoff", Mathf.Clamp(1.3f - (Time.time - timer) / dwellTimer * 1.3f, 0.0f, 1.0f));
        }

        dwellCircle.GetComponent<Renderer>().sharedMaterial.SetTextureOffset("_MainTex", Vector2.up * 0.27f);
        dwellCircle.GetComponent<Renderer>().sharedMaterial.SetTextureScale("_MainTex", Vector2.one);

        twistCrosshair.SetActive(selected && lastMode == InteractMode.Twist && twistVisual == 0);
        if(lastMode == InteractMode.Twist)
        {
            Quaternion straightRot = Quaternion.LookRotation(transform.forward, Vector3.left);
            Vector3 crosshairEuler = new Vector3(0, -90, 90);
            crosshairEuler.x = transform.rotation.eulerAngles.z;
            crosshairEuler.x = crosshairEuler.x > 180 ? crosshairEuler.x-360 : crosshairEuler.x;
            float angdiff = (crosshairEuler.x-startAngle)*twistMultiplier;
            crosshairEuler.x = Mathf.Clamp(angdiff, -45f, 45f);

            otherCrosshair.color = rollReset ? Color.green : Color.red;

            if(angdiff < 0 && selected)
            {
                dwellCircle.GetComponent<Renderer>().sharedMaterial.SetTextureOffset("_MainTex", Vector2.up * 0.72f);
                dwellCircle.GetComponent<Renderer>().sharedMaterial.SetTextureScale("_MainTex", new Vector2(1, -1));
            }

            if (Mathf.Abs(angdiff) > 5f && selected)
            {
                dwellCircle.SetActive(twistVisual == 1 && rollReset);
                dwellCircle.GetComponent<Renderer>().sharedMaterial.SetFloat("_Cutoff", 1f - (Mathf.Abs(angdiff)-5) / 40f);
            }

            twistCrosshair.transform.GetChild(0).localRotation = Quaternion.Euler(crosshairEuler);
            if ((angdiff <= -45f || angdiff >= 45f) && rollReset && selected)
            {
                selected.SendMessage("Interact");
                timer = 0;
                rollReset = false;
            }
            if (angdiff > -30f && angdiff < 30f)
                rollReset = true;
        }
    }
}
