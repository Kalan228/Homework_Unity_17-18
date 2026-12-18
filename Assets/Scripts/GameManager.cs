// прост овызывает разные события, ставит флаги и включает/выключает время
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public string menuScene = "MainMenu";
    public UnityEvent onWin = new UnityEvent();
    public UnityEvent onLose = new UnityEvent();

    [HideInInspector] public bool gameOver;
    [HideInInspector] public bool won;

    private void Awake()
    {
        Time.timeScale = 1;
        gameOver = false;
        won = false;
    }

    public void Win()
    {
        if (gameOver) return;
        gameOver = true;
        won = true;
        Time.timeScale = 0;
        onWin.Invoke();
    }

    public void Lose()
    {
        if (gameOver) return;
        gameOver = true;
        won = false;
        Time.timeScale = 0;
        onLose.Invoke();
    }

    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OpenMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(menuScene);
    }
}
