using UnityEngine;
using UnityEngine.UI;

public class LogicScript : MonoBehaviour
{
    public int score;
    public Text displayScore;

    [ContextMenu("Increase score")]
    public void addScore()
    {
        score += 1;
        displayScore.text = "Score: "+score.ToString();
    }

}
