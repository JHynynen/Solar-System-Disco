using UnityEngine;

public class Grabbable : Interactive
{
    [SerializeField] float grabSpeed = 5f;
    public bool useGravity = true;
    static Transform grabbed = null;
    static Camera cam = null;
    Rigidbody rb;
    Vector3 targetPoint;
    //float grabDistance = 0f;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        targetPoint = GameObject.FindWithTag("Spawner").transform.position;
    }

    public new void Interact()
    {
        if (grabbed != transform)
        {
            grabbed = transform;
            //grabDistance = Vector3.Distance(cam.transform.position, transform.position);
        }
        else
            grabbed = null;
    }

    void Update()
    {
        if (!cam && Camera.main)
            cam = Camera.main;

        rb.useGravity = grabbed != transform && useGravity;

        if (grabbed == transform)
        {
            //Vector3 targetPoint = cam.transform.position + cam.transform.forward * grabDistance;
            //Debug.LogFormat("cam.forward: {0}, cam.position: {1}, grabDistance: {2}, self.position: {3}", cam.transform.forward, cam.transform.position, grabDistance, transform.position);
            rb.linearVelocity = (targetPoint - transform.position) * grabSpeed;
        }
    }
}
