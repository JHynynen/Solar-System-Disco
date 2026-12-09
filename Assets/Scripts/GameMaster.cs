using UnityEngine;

public class GameMaster : MonoBehaviour
{
    bool firstTime = true;
    startCoordinator coordinator;

    void Awake()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("GameMaster");

        if (objs.Length > 1 && !firstTime)
        {
            Destroy(this.gameObject);
        }

        DontDestroyOnLoad(this.gameObject);
    }

    void Start(){
        if (firstTime) { firstTime = false; }
        else if (GameObject.FindWithTag("GameController").GetComponent<startCoordinator>()) {
            coordinator = GameObject.FindWithTag("GameController").GetComponent<startCoordinator>();
            coordinator.nightButtonPressed();
        }
    }
}
