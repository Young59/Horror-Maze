using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public AudioSource footstepSource;     // 발소리 오디오 소스

    private Vector3 lastPosition;          // 이전 프레임 위치
    private bool isMoving = false;         // 이동 중 여부

    void Start()
    {
        lastPosition = transform.position;

        if (footstepSource != null)
        {
            footstepSource.loop = true;
            footstepSource.Stop();         // 시작 시 발소리 중지
        }
    }

    void Update()
    {
        bool currentlyMoving = IsMoving();

        // 이동 시작 시 발소리 재생
        if (currentlyMoving && !isMoving)
        {
            if (footstepSource != null && !footstepSource.isPlaying)
                footstepSource.Play();
        }
        // 이동 멈출 시 발소리 중지
        else if (!currentlyMoving && isMoving)
        {
            if (footstepSource != null && footstepSource.isPlaying)
                footstepSource.Stop();
        }

        isMoving = currentlyMoving;
        lastPosition = transform.position;
    }

    // 일정 거리 이상 이동했는지 확인
    bool IsMoving()
    {
        float distance = Vector3.Distance(transform.position, lastPosition);
        return distance > 0.01f;
    }
}
