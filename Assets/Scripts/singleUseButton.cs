using UnityEngine;
using UnityEngine.Events;

public class singleUseButton : Interactive
{
    public UnityEvent pressed;

    void Start(){
        pressed = new UnityEvent();
    }

    void Update(){
        
    }

    public new void Interact(){
        pressed.Invoke();
    }
}
