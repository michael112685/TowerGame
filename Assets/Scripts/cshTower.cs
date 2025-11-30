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
    float fireSpeed;
    [SerializeField]
    float fastFireSpeed;
    [SerializeField]
    float homingFireSpeed = 5.0f;
    [SerializeField]
    float homingDuration = 0.5f;
    [SerializeField]
    float homingRotateSpeed = 720.0f;
    float currentTime =0.0f;
    [SerializeField]
    float bulletDestroyTime = 5.0f;
    cshPlayerController playerController;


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
        playerController = Player.GetComponent<cshPlayerController>();
    }

    // Update is called once per frame
    void Update()
    {

        currentTime += Time.deltaTime;
        if(currentTime > Cooltime)
        {
            currentTime = 0.0f;
            Cooltime = Random.Range(2, 8);
            // 0~99 범위 (100%)
            int rand = Random.Range(0, 100);
            GameObject prefab = null;
            // 분포 (원하는대로 바꿔도 됨)
            // 0~9   : 10%  -> 회복탄
            // 10~29 : 20%  -> 추적탄
            // 30~39 : 10%  -> 빠른 탄
            // 40~99 : 60%  -> 일반 탄
            if (rand < 10)
            {
                // 10% 회복탄
                prefab = InstantiatemyPrefab(healSphere);
                cshBullet healBullet = prefab.GetComponent<cshBullet>();
                healBullet.Init(Player, fireSpeed, 0, 0, false, bulletDestroyTime);
            }
            else if (rand < 30)
            {
                // 20% 추적탄
                prefab = InstantiatemyPrefab(bullet);

                cshBullet homing = prefab.GetComponent<cshBullet>();
                homing.Init(Player, homingFireSpeed, homingDuration, homingRotateSpeed, true, bulletDestroyTime);
                playerController.uiManager.AddScore("bulletFire");
            }
            else if (rand < 40)
            {
                // 10% 빠른 탄
                prefab = InstantiatemyPrefab(bullet);
                cshBullet fastBullet = prefab.GetComponent<cshBullet>();
                fastBullet.Init(Player, fastFireSpeed, 0, 0, false, bulletDestroyTime);
                playerController.uiManager.AddScore("bulletFire");
            }
            else
            {
                // 나머지 60% 일반 탄
                prefab = InstantiatemyPrefab(bullet);
                cshBullet normalBullet = prefab.GetComponent<cshBullet>();
                normalBullet.Init(Player, fireSpeed, 0, 0, false, bulletDestroyTime);
                playerController.uiManager.AddScore("bulletFire");
            }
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