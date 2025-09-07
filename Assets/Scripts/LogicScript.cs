using UnityEngine;
using UnityEngine.UI; // for referencing text
using UnityEngine.SceneManagement; // for loading the restart scene

public class LogicScript : MonoBehaviour
{
    public int playerScore = 0;
    public Text scoreText;
    public GameObject gameOverScreen;
    public int highScore = 0;
    public BirdScript birdScript;

    [ContextMenu("Increase Score")]
    public void addScore()
    {
        playerScore++;
        scoreText.text = "Score: " + playerScore.ToString();
    }

    public void gameOver()
    {
        birdScript.birdIsAlive = false;
        gameOverScreen.SetActive(true);
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); //loads the current scene again
    }
}
