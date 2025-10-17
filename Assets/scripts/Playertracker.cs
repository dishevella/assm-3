using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Playertracker : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform playerposition;
    public float yoffset = 5f;
    void Update()
    {
        Vector3 newPosition = playerposition.transform.position;
        newPosition.y = yoffset;
        this.transform.position = newPosition;
    }
}
