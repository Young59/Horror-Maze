using UnityEngine;
using UnityEngine.SceneManagement;

public class Restart : MonoBehaviour
{
    // 현재 씬("Maze")을 다시 로드하여 게임 재시작
    public void RestartGame()
    {
        SceneManager.LoadScene("Maze");
    }

    // 게임 종료
    public void ExitGame()
    {
        Application.Quit();
    }
}
