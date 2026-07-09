using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorChildTrigger : MonoBehaviour
{
    private DisappearingFloor parent;

    private void Start()
    {
        parent = GetComponentInParent<DisappearingFloor>();

    }


    private void OnTriggerEnter(Collider other)
    {

        Debug.Log("oaoaoaoa");

        parent.OnChildEnter(other);
    }

    private void OnTriggerExit(Collider other)
    {
        parent.OnChildExit(other);
    }
}
