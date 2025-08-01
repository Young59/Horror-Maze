using UnityEngine;

public class SwitchButton : MonoBehaviour
{
    public bool isActivated = false;              // 스위치 활성화 여부
    public Light newLight;                        // 스위치 상태 표시용 조명
    public AudioSource switchSound;               // 스위치 사운드
    public MonsterController monsterController;   // 몬스터 컨트롤러 참조

    HandController playerHand;                    // 손(Hand) 트리거 참조

    void OnTriggerEnter(Collider coll)
    {
        if (coll.CompareTag("Hand"))
        {
            playerHand = coll.GetComponent<HandController>();
            if (playerHand != null)
            {
                playerHand.SetText("조작하기\n(Trigger)");
            }
        }
    }

    void OnTriggerStay(Collider coll)
    {
        if (coll.CompareTag("Hand") && playerHand != null && !isActivated)
        {
            if (playerHand.isTrigger)
            {
                ActivateSwitch();
            }
        }
    }

    void OnTriggerExit(Collider coll)
    {
        if (coll.CompareTag("Hand") && playerHand != null)
        {
            playerHand.SetText("");
            playerHand = null;
        }
    }

    // 스위치 활성화 처리
    void ActivateSwitch()
    {
        isActivated = true;
        playerHand.SetText("스위치가 작동했다.");

        if (newLight != null)
        {
            newLight.color = Color.green; // 스위치 상태를 시각적으로 표시
        }

        if (switchSound != null)
        {
            switchSound.Play(); // 사운드 재생
        }

        if (monsterController != null)
        {
            monsterController.IncreaseSwitchCount(); // 몬스터에 스위치 활성 정보 전달
        }
    }
}
