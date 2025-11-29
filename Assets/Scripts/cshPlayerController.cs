using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cshPlayerController : MonoBehaviour
{
    public float moveSpeed = 2f; // 기본 이동속도
    Animator animator; // 애니메이터 받아오기
    float isrunning; // 달리기 함수

    public cshUIManager uiManager; // ui매니저 받아오기
    
    public float HP; // 체력
    public float maxHP = 10;

    [SerializeField]
    float currentTime; 
    public float skillCooltime = 10f; //쿨타임 함수
    // 무적 스킬 사용 여부
    bool isInvincibleSkill = false;
    // 무적 여부
    bool isInvincible = false;
    // 무적 지속 시간
    public float invincibleDuration;
    // 총알 속도 감소 스킬 사용 여부
    bool isBulletSlowSkill = false;
    // 총알 속도 감소 스킬 사용 중 여부
    public bool bulletSlow = false;
    // 총알 속도 감소 지속 시간
    public float bulletSlowDuration;
    // 총알 속도 감소 배율
    public float bulletSlowFactor;
    // 총알 삭제 스킬 사용 여부
    bool isBulletDestroySkill = false;
    
    
    // Start is called before the first frame update
    void Start()
    {
        HP = maxHP; // 체력 및 달리기 속도 초기값 설정
        isrunning = 1.0f;
        animator = GetComponent<Animator>(); // 애니메이터 컴포넌트 받기

        if (uiManager == null)
            uiManager = FindObjectOfType<cshUIManager>(); // 오류 방지
    }

    // Update is called once per frame
    void Update()
    {
        currentTime += Time.deltaTime;
        //float movex = Input.GetAxis("Horizontal");
        //float movez = Input.GetAxis("Vertical");
        //Vector3 movement = new(movex, 0f, movez);
        //transform.position += movement * moveSpeed;

        Vector3 movement = Vector3.zero;
        if (Input.GetKey(KeyCode.W))
        {
            movement += Vector3.forward;
        }
        if (Input.GetKey(KeyCode.A))
        {
            movement += Vector3.left;
        }
        if (Input.GetKey(KeyCode.S))
        {
            movement += Vector3.back;
        }
        if (Input.GetKey(KeyCode.D))
        {
            movement += Vector3.right;
        }
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            isrunning = 1.5f;
        }
        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            isrunning = 1.0f;
        }
        if (Input.GetKeyDown(KeyCode.Alpha1) && !isInvincibleSkill)
        {
            // 무적
            isInvincibleSkill = true;
            StartCoroutine(InvincibilityCoroutine());
        }
        if (Input.GetKeyDown(KeyCode.Alpha2) && !isBulletSlowSkill)
        {
            // 총알 속도 감소
            isBulletSlowSkill = true;
            StartCoroutine(BulletSlowCoroutine());
        }
        if (Input.GetKeyDown(KeyCode.Alpha3) && !isBulletDestroySkill)
        {
            // 총알 삭제
            isBulletDestroySkill = true;
            DestroyBullets();
        }
        movement.Normalize();

        if(movement.magnitude > 0.1f) {

            Quaternion q = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.Lerp(transform.rotation, q, 0.1f);
            //transform.LookAt(transform.position+ movement);
        }


        transform.Translate(movement * Time.deltaTime * moveSpeed, Space.World);
        animator.SetFloat("movement", movement.magnitude * isrunning);


    }

    // 화면에 있는 모든 총알 삭제
    void DestroyBullets()
    {
        GameObject[] bullets;
        bullets = GameObject.FindGameObjectsWithTag("Bullet");

        /*for(int i=0; i<bullets.Length; i++)
        {
            Destroy(bullets[i]);
        }*/

        foreach (GameObject bullet in bullets)
            Destroy(bullet);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            Destroy(other.gameObject);
            // 무적시 대미지 무시
            if (isInvincible) return;

            HP--;

            if (HP <= 0)
            {
                HP = 0;
                uiManager.ShowGameOverUI();
            }
        }

        if (other.CompareTag("Heal"))
        {
            Destroy(other.gameObject);
            uiManager.AddScore("heal");
            HP += 3;

            if (HP > maxHP)
                HP = maxHP;
        }
    }

    // 무적 지속 시간 동안 대미지 무시
    private IEnumerator InvincibilityCoroutine()
    {

        isInvincible = true;
        
        yield return new WaitForSeconds(invincibleDuration);
        isInvincible = false;
    }

    // 총알 속도 감소 지속 시간 동안 전역 속도 배율 변경
    private IEnumerator BulletSlowCoroutine()
    {
        bulletSlow = true;
        yield return new WaitForSeconds(bulletSlowDuration);
        bulletSlow = false;
    }
}
