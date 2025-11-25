using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cshRepairZone : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        //Debug.Log("Trigger Enter");
        // if tag가 Tower인 객체가 들어온경우 then
        // 총알 최대갯수만큼 재충전
        if (other.CompareTag("Tower"))
        {
            other.GetComponent<cshTower>().Reload();
        }
    }

}
