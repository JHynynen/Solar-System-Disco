using UnityEngine;

public class planetCoordinator : MonoBehaviour
{
    [SerializeField] GameObject spawnButton;
    [SerializeField] Light sun;
    [SerializeField] GameObject[] planets;
    [SerializeField] float gravity;
    [SerializeField] float temperature;
    [SerializeField] float lightScale;
    [SerializeField] float pressure;
    
    void Start()
    {
        Physics.gravity = Vector3.down * gravity * 9.81f;
        sun.intensity = lightScale;
    }

    void Update()
    {
        
    }
}
