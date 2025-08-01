using UnityEngine;

public class DoorObject : MonoBehaviour
{
    public SwitchButton[] switches;          // 문을 여는 데 필요한 스위치들
    public AudioSource DoorSound;            // 문이 열릴 때 재생되는 사운드

    HandController playerHand;               // 플레이어 손 컨트롤러 참조
    Animation doorAni;                       // 문 애니메이션
    bool isDoorOpen = false;                 // 문 열림 여부

    void Start()
    {
        doorAni = GetComponent<Animation>();
    }

    void Update()
    {
        // 모든 스위치가 활성화되면 문 열림 가능 상태로 설정
        if (!isDoorOpen && AllSwitchesActivated())
        {
            isDoorOpen = true;
        }
    }

    // 모든 스위치가 활성화되었는지 확인
    bool AllSwitchesActivated()
    {
        foreach (SwitchButton sw in switches)
        {
            if (!sw.isActivated)
                return false;
        }
        return true;
    }

    // 손이 문 영역에 들어왔을 때 텍스트 표시
    void OnTriggerEnter(Collider coll)
    {
        if (coll.CompareTag("Hand"))
        {
            playerHand = coll.GetComponent<HandController>();
            playerHand.SetText("조사하기\n(Trigger)");
        }
    }

    // 손이 영역에 머물면서 트리거를 누르면 문 작동
    void OnTriggerStay(Collider coll)
    {
        if (coll.CompareTag("Hand") && playerHand != null && playerHand.isTrigger)
        {
            if (isDoorOpen)
            {
                // 문 열기
                doorAni.Play();
                DoorSound.Play();
                playerHand.SetText("");
            }
            else
            {
                // 문이 잠겨 있음
                playerHand.SetText("문이 잠겨 있다.");
            }
        }
    }

    // 손이 영역을 벗어나면 텍스트 제거
    void OnTriggerExit(Collider coll)
    {
        if (coll.CompareTag("Hand") && playerHand != null)
        {
            playerHand.SetText("");
            playerHand = null;
        }
    }
}
