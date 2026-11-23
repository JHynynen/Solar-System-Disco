using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class explode : Interactive
{
    List<Transform> children;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        children = new List<Transform>();
        foreach (Transform child in this.gameObject.transform){
            children.Add(child);
        }

        foreach (Transform child in children){
            child.gameObject.SetActive(false);
        }
        children[0].gameObject.SetActive(true);
    }

    void Explode(){
        bool first = true;
        foreach (Transform child in children){
            child.gameObject.SetActive(true);
            if (first){
                first = false;
                continue;
            }
            Vector3 force = Random.onUnitSphere * (Random.value * 10.0f);
            child.GetComponent<Rigidbody>().AddForce(force, ForceMode.VelocityChange);
        }
        children[0].gameObject.SetActive(false);
        this.gameObject.GetComponent<BoxCollider>().enabled = false;
    }

    public new void Interact(){
        Explode();
    }
}
