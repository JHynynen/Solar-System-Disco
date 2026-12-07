using UnityEngine;
using UnityEngine.Events;

public class jupiterLight : MonoBehaviour
{
    [SerializeField] Light lampLight;
    [SerializeField] Material lampMaterial;
    [SerializeField] singleUseButton button;

    void Start() {
        button.pressed.AddListener(on);
    }

    public void on(){
        Debug.Log("activate!");
        lampMaterial.EnableKeyword("_EMISSION");
        lampLight.enabled = true;
        button.gameObject.SetActive(false);
    }
}
