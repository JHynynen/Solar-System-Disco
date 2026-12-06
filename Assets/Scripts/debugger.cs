using UnityEngine;

public class debugger : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!cam && Camera.main)
            cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.LogFormat("cam.forward: {0}, player.forward: {1}", cam.transform.forward, player.transform.forward);
        //Debug.Log(cam == Camera.main);
    }
}
