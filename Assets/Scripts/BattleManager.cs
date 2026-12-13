using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    public int enemiesRemaining;
    public bool IsOver { get; private set; }
    public string Result { get; private set; }

    void Awake() { Time.timeScale = 1f; }

    public void OnPlayerDied() { Finish("YOU DIED"); }

    public void OnEnemyDied()
    {
        if (IsOver) return;
        enemiesRemaining = Mathf.Max(0, enemiesRemaining - 1);
        if (enemiesRemaining == 0) Finish("VICTORY!");
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void Finish(string result)
    {
        if (IsOver) return;
        Result = result;
        IsOver = true;
        Time.timeScale = 0f;
    }
}
