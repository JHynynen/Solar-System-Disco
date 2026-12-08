using UnityEngine;
using UnityEngine.Events;

public class jupiterLight : MonoBehaviour
{
    [SerializeField] Light[] lampLights;
    [SerializeField] Material lampMaterial;
    [SerializeField] singleUseButton button;

    void Start() {
        button.pressed.AddListener(onButtonPressed);
        lampMaterial.DisableKeyword("_EMISSION");
    }

    public void onButtonPressed(){
        Debug.Log("activate!");
        lampMaterial.EnableKeyword("_EMISSION");
        foreach (Light light in lampLights) {
            light.enabled = true;
        }
        button.gameObject.SetActive(false);
    }
}
