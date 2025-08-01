using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class MonsterController : MonoBehaviour
{
    public Transform player;                // 추적 대상 (플레이어)
    public float chaseDistance = 999f;      // 추적 시작 거리
    public int switchCount = 0;             // 활성화된 스위치 개수
    public AudioClip heartbeat;             // 심장박동 사운드
    public float killDistance = 0.5f;       // 플레이어 사망 거리

    NavMeshAgent agent;
    Animator animator;
    bool isRunning = false;
    AudioSource heartbeatSrc;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        // 심장박동 사운드 설정
        heartbeatSrc = gameObject.AddComponent<AudioSource>();
        heartbeatSrc.clip = heartbeat;
        heartbeatSrc.loop = true;
        heartbeatSrc.playOnAwake = false;
        heartbeatSrc.spatialBlend = 1f;
    }

    void Update()
    {
        float dist = Vector3.Distance(transform.position, player.position);

        // 추적 거리 내에 있을 경우 플레이어 추적
        if (dist <= chaseDistance)
        {
            if (agent.isStopped) agent.isStopped = false;
            agent.speed = 1.3f;
            agent.SetDestination(player.position);
        }

        // 일정 스위치 수 이상이면 달리기 상태 진입
        if (!isRunning && switchCount >= 3)
        {
            isRunning = true;
        }

        // 애니메이션 속도 설정
        if (isRunning)
        {
            animator.SetFloat("Speed", 4.0f); // 달리는 애니메이션
        }
        else
        {
            animator.SetFloat("Speed", agent.velocity.magnitude); // 걷는 속도
        }

        UpdateHeartbeat(dist);
        CheckKillCondition(dist);
    }

    // 거리 기반 심장박동 사운드 볼륨 조절
    void UpdateHeartbeat(float distance)
    {
        if (heartbeatSrc != null)
        {
            if (distance < 10f)
            {
                if (!heartbeatSrc.isPlaying)
                    heartbeatSrc.Play();

                float minVolume = 0.2f;
                float maxVolume = 1f;
                float volume = Mathf.Clamp(1f - (distance / 10f), minVolume, maxVolume);
                heartbeatSrc.volume = volume;
            }
            else
            {
                if (heartbeatSrc.isPlaying)
                    heartbeatSrc.Stop();
            }
        }
    }

    // 사망 거리 이내 접근 시 플레이어 리셋
    void CheckKillCondition(float distance)
    {
        if (distance <= killDistance)
        {
            SceneManager.LoadScene("Maze"); // 사망 시 씬 리셋
        }
    }

    // 외부에서 스위치 카운트 증가
    public void IncreaseSwitchCount()
    {
        switchCount++;
    }
}
