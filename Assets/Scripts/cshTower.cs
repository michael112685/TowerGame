using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cshTower : MonoBehaviour
{
    [SerializeField]
    GameObject bullet;
    [SerializeField]
    Transform SpawnPos; // 총알이 생성되는 지점 생성
    [SerializeField]
    GameObject healSphere;

    [SerializeField]
    float Cooltime = 3.0f;

    [SerializeField]
    float fireSpeed = 300.0f;
    float currentTime =0.0f;


    // 총알 최대 한도 갯수 선언
    [SerializeField]
    int MaxBulletCount;

    // 현재 총알 갯수 선언
    [SerializeField]
    int CurrentBulletCount;

    [SerializeField]
    GameObject Player;
    public void Reload()
    {
        CurrentBulletCount = MaxBulletCount;
    }

    // Start is called before the first frame update
    void Start()
    {
        // 현재총알 충전
        CurrentBulletCount = MaxBulletCount;
        Cooltime = Random.Range(2,8);
    }

    // Update is called once per frame
    void Update()
    {

        currentTime += Time.deltaTime;
        if(currentTime > Cooltime)
        {
            currentTime = 0.0f;
            Cooltime = Random.Range(2, 8);
            int randdice = Random.Range(1, 11);
            GameObject prefab = null;
            if (randdice != 1)
            {
                prefab = InstantiatemyPrefab(bullet);
                fireSpeed = 200.0f;
            }
            else
            {
                prefab = InstantiatemyPrefab(healSphere);
                fireSpeed = 100.0f;
            }
            prefab.GetComponent<Rigidbody>().AddForce(transform.forward * fireSpeed);
            Destroy(prefab, 5.0f);
        }

        transform.LookAt(Player.transform);
        // Space키를 누르면 총알 발사
        // if 현재 남은 총알이 없는경우 then
        //      발사 못함.
        // 
        //currentTime += Time.deltaTime;
        //if (currentTime > Cooltime)
        //{
        //    currentTime = 0.0f;
        //    GameObject prefabBullet = Instantiate(bullet, SpawnPos.position, transform.rotation);
        //    prefabBullet.GetComponent<Rigidbody>().AddForce(transform.forward * 500f);
        //}
    }

    GameObject InstantiatemyPrefab(GameObject go)  
    {
        return Instantiate(go, SpawnPos.position, transform.rotation);
    }
}
// 총알, 힐스피어 prefab 생성 후 Tower에 해당 prefab 정보 삽입