using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cshEnemy : MonoBehaviour
{
    // Çï¸®ÆÝÆ® Ã¼·Â ¼±¾ð
    [SerializeField]
    int Hp;
    private void OnCollisionEnter(Collision collision)
    {
        // Ã¼·Â--
        if (collision.gameObject.tag == "Bullet")
        {
            Hp--;
            // ÃÑ¾ËÀÌ ´êÀ¸¸é ÃÑ¾Ë »èÁ¦
            Destroy(collision.gameObject);
            if (Hp <= 0)
            {
                Destroy(gameObject);
            }
            // if Ã¼·Â == 0 then
            //     Çï¸®ÆÝÆ® »ç¸Á
            // Destroy(...);
            Debug.Log("Collision!!");
        }
    }
}
