using UnityEngine;
using UnityEngine.Events;

public class singleUseButton : Interactive
{
    [SerializeField] UnityEvent pressed;

    public new void Interact(){
        pressed.Invoke();
    }
}
