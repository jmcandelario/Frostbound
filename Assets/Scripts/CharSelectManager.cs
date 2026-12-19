using UnityEngine;

public class CharSelectManager : MonoBehaviour
{
    [SerializeField] GameObject scoreCanvas;
    [SerializeField] GameObject p1Sprite;
    [SerializeField] GameObject p2Sprite;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 0;
    }

    void BeginGame()
    {
        Time.timeScale = 1f;
        scoreCanvas.SetActive(true);
        gameObject.SetActive(false);
    }

    public void P1()
    {
        p1Sprite.SetActive(true);
        BeginGame();
    }

    public void P2()
    {
        p2Sprite.SetActive(true);
        BeginGame();
    }

}
