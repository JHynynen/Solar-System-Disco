using UnityEngine;

public class gazeable : MonoBehaviour
{
    Canvas infoScreen;
    [SerializeField] string info;

    void Start()
    {
        infoScreen = GetComponentsInChildren<Canvas>()[0];
        infoScreen.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnGazeEnter()
    {
        infoScreen.enabled = true;
    }

    public void OnGazeExit()
    {
        Debug.Log("Gazeable enabled");
        infoScreen.enabled = false;
    }
}
