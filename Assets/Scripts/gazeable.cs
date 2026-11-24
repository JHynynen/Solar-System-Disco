using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class gazeable : Interactive
{
    Canvas infoScreen;
    CameraInteract interactor;
    bool isDisplaying;
    [SerializeField] string info;
    [SerializeField] string scene;

    void Start()
    {
        infoScreen = GetComponentsInChildren<Canvas>()[0];
        interactor = Camera.main.GetComponentsInChildren<CameraInteract>()[0];
        infoScreen.enabled = false;
        isDisplaying = false;
    }

    void Update(){
        RaycastHit hit = CameraInteract.GetLatestHit();
        if (hit.transform != null && hit.transform.gameObject == this.gameObject){
            if (!isDisplaying){ isDisplaying = true; }
        }
        else if (isDisplaying) { isDisplaying = false; }

        if (infoScreen.enabled != isDisplaying) { infoScreen.enabled = isDisplaying; }

    }

    void LateUpdate() {
        // billboard it
        transform.LookAt(Camera.main.transform.position, Vector3.up);
    }

    public new void Interact(){
        SceneManager.LoadScene(scene);
    }
}
