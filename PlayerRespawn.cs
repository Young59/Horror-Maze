using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 startPosition;   // 초기 시작 위치 저장용

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // 낙사 시 위치 리셋
        if (transform.position.y <= -4f)
        {
            Respawn();
        }
    }

    // 시작 위치로 되돌리기
    void Respawn()
    {
        transform.position = startPosition;
    }
}
