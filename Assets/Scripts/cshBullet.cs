using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cshBullet : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    } // ÃÑ¾Ë³¢¸® ´êÀ» ½Ã ÆÄ±«
}
