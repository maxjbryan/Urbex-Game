using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grappling : MonoBehaviour
{      
    [Header("Refrences")]
    private PlayerController pm;
    public Transform cam;
    public Transform grapGunTip;
    public LayerMask whatIsGrappleable;
    public LineRenderer lr;

    [Header("Grappling")]
    public float maxGrappleDist;
    public float grappleDelay;

    private Vector3 grapplePoint;

    [Header("Cooldown")]
    public float GrapplingCooldown;
    private float GrapplingCdTimer;

    [Header("Input")]
    public KeyCode grappleKey;
    private bool isGrappling;
    
    void Start() {
        pm = GetComponent<PlayerController>();
    }
    void Update() {
        if(Input.GetKeyDown(grappleKey)) {
            StartGrapple();
        }
        if (GrapplingCdTimer > 0) {
            GrapplingCdTimer -= Time.deltaTime;
        }
    }
    private void LateUpdate () {
        if (isGrappling) {
            lr.SetPosition(0, grapGunTip.position);
        }
    }
    void StartGrapple() {
        if (GrapplingCdTimer > 0) {
            return;
        } else {
            pm.freeze = true;
            isGrappling = true;
            RaycastHit hit;
            // ray hit something (grapple hit something)
            if (Physics.Raycast(cam.position, cam.forward, out hit, maxGrappleDist, whatIsGrappleable)) { // start of ray, direction, ray length, layermask grapple interacts with
                grapplePoint = hit.point;
                Invoke(nameof(ExecuteGrapple), grappleDelay);
            }
            // ray didnt hit anything (grapple didnt)
            else {
                grapplePoint = cam.position + cam.forward * maxGrappleDist;
                Invoke(nameof(StopGrapple), grappleDelay);
            }
            lr.enabled = true;
            lr.SetPosition(1, grapplePoint);
        }
    }
    void ExecuteGrapple() {
        pm.freeze = false;
    }
    void StopGrapple() {
        isGrappling = false;
        GrapplingCdTimer = GrapplingCooldown;
        lr.enabled = false;
        pm.freeze = false;
    }
}
 