using UnityEngine;
using UnityEngine.Events;

public class coordinaror : MonoBehaviour
{
    [SerializeField] Light lantern;
    [SerializeField] Light sun;
    [SerializeField] GameObject nightButton;
    [SerializeField] GameObject[] planets;
    [SerializeField] Material nightSky;
    [SerializeField] Material lamp;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lantern.enabled = false;
        sun.enabled = true;
        nightButton.SetActive(true);
        foreach (GameObject planet in planets){
            planet.SetActive(false);
        }
        lamp.DisableKeyword("_EMISSION");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void nightButtonPressed(){
        RenderSettings.skybox = nightSky;
        sun.enabled = false;
        lantern.enabled = true;
        foreach (GameObject planet in planets) {
            planet.SetActive(true);
        }
        nightButton.SetActive(false);
        lamp.EnableKeyword("_EMISSION");
    }
}
