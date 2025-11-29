using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cshBullet : MonoBehaviour
{
    [Header("추적 설정")]
    public float homingDuration;   // 몇 초 동안 추적할지 (기본값 0.5)
    public float speed;             // 이동 속도 (기본값 20)
    public float rotateSpeed;      // 초당 회전 속도(도 단위) ? 좀 더 크게

    private GameObject target;
    private Rigidbody rb;
    private bool isHoming = false;
    private cshPlayerController playerController;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.useGravity = false;
            rb.isKinematic = false;
        }
    }

    /// <summary>
    /// 발사 직후 타워에서 호출
    /// </summary>
    public void Init(GameObject player, float overrideSpeed = 4f, float overrideDuration = 0f, float overrideRotateSpeed = 0f, bool isHomingFire = false, float bulletDestroyTime = 5.0f)
    {
        target = player;
        playerController = target.GetComponent<cshPlayerController>();

        if (overrideSpeed > 0f)
            speed = overrideSpeed;

        if (overrideDuration > 0f)
            homingDuration = overrideDuration;

        if (overrideRotateSpeed > 0f)
            rotateSpeed = overrideRotateSpeed;

        isHoming = isHomingFire;

        if (target != null)
        {
            Vector3 dir = (target.transform.position - transform.position).normalized;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.0001f)
            {
                transform.rotation = Quaternion.LookRotation(dir);
                rb.velocity = dir * speed * (playerController.bulletSlow ? playerController.bulletSlowFactor : 1f);
            }
        }

        StartCoroutine(StopHomingAfterTime());
        StartCoroutine(DestroyAfterTime(bulletDestroyTime));
    }

    void FixedUpdate()
    {
        if (rb == null || target == null) return;

        // 1) 유도 중일 때만 타겟을 향해 회전
        if (isHoming)
        {
            Vector3 dir = target.transform.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude >= 0.0001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir);
                rb.MoveRotation(
                    Quaternion.RotateTowards(
                        rb.rotation,
                        targetRot,
                        rotateSpeed * Time.fixedDeltaTime
                    )
                );
            }
        }

        // 2) 항상 속도는 다시 세팅 (유도 끝난 후에도!)
        float slowFactor = 1f;
        if (playerController != null && playerController.bulletSlow)
        {
            slowFactor = playerController.bulletSlowFactor;   // 예: 0.3f
        }

        rb.velocity = transform.forward * speed * slowFactor;
    }

    private IEnumerator StopHomingAfterTime()
    {
        float duration = Mathf.Max(0.05f, homingDuration);

        yield return new WaitForSeconds(duration);

        // 유도만 끄고, 속도는 계속 FixedUpdate에서 관리
        isHoming = false;
    }

    private IEnumerator DestroyAfterTime(float time)
    {
        yield return new WaitForSeconds(time);
        playerController.uiManager.AddScore("bulletDestroy");
        Destroy(gameObject);
    }
}