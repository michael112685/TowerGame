using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cshScript : MonoBehaviour
{
    
    Transform trans;
    Vector3 newpos;
    float movez = 0;
    // Start is called before the first frame update
    void Start()
    {
        newpos = new(0,1f,0);
    
        // Debug.Log("Start: Hello world");

        // trans = GetComponent<Transform>();
        // trans.position = newpos;

        transform.position = newpos;
       
    }

    // Update is called once per frame
    void Update()
    {
        
        movez += 0.01f;
        newpos = new(0, 1f, movez);

        // trans.position = newpos;
        transform.position = newpos;

        // Debug.Log("Update: Hello world");
    }
}
