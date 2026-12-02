using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int totalCrates = 10;
    public int deliveredCrates = 0;

    private float startTime;
    private float finalTime;

    private bool missionCompleted = false;
    private bool gameOver = false;

    void Start()
    {
        startTime = Time.time;
    }

    public void CrateDelivered()
    {
        if (missionCompleted || gameOver)
            return;

        deliveredCrates++;

        Debug.Log("Crate delivered: " + deliveredCrates + "/" + totalCrates);

        if (deliveredCrates >= totalCrates)
        {
            missionCompleted = true;
            finalTime = Time.time - startTime;

            Debug.Log("MISSION COMPLETED!");
        }
    }

    public void RopeBroken()
    {
        if (missionCompleted || gameOver)
            return;

        gameOver = true;
        Debug.Log("GAME OVER - Rope broken!");
    }

    void Update()
    {
        if ((missionCompleted || gameOver) && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void OnGUI()
    {
        GUI.Label(
            new Rect(Screen.width / 2 - 100, 10, 250, 30),
            "Delivered: " + deliveredCrates + " / " + totalCrates
        );

        if (missionCompleted)
        {
            GUI.Box(
                new Rect(Screen.width / 2 - 150, Screen.height / 2 - 75, 300, 150),
                "MISSION COMPLETED"
            );

            GUI.Label(
                new Rect(Screen.width / 2 - 100, Screen.height / 2 - 25, 250, 30),
                "Time: " + finalTime.ToString("F1") + " seconds"
            );

            GUI.Label(
                new Rect(Screen.width / 2 - 100, Screen.height / 2 + 10, 250, 30),
                "Press R to restart"
            );
        }

        if (gameOver)
        {
            GUI.Box(
                new Rect(Screen.width / 2 - 150, Screen.height / 2 - 75, 300, 150),
                "GAME OVER"
            );

            GUI.Label(
                new Rect(Screen.width / 2 - 100, Screen.height / 2 - 25, 250, 30),
                "The rope has broken!"
            );

            GUI.Label(
                new Rect(Screen.width / 2 - 100, Screen.height / 2 + 10, 250, 30),
                "Press R to restart"
            );
        }
    }
}