using UnityEngine;

public class spawner : Interactive
{
    [SerializeField] GameObject physicsCubePrefab;
    [SerializeField] GameObject spawnLocation;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public new void Interact() {
        spawn();
    }

    private void spawn(){
        Instantiate(physicsCubePrefab, spawnLocation.transform.position, Quaternion.Euler(spawnLocation.transform.forward));
    }
}
