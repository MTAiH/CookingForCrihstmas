using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.InputSystem.Controls;
public class ShopScoreAndTimer : MonoBehaviour
{
    [SerializeField] Text ScoreGame;
    [SerializeField] Text ScoreGameEnd;
    [SerializeField] Text timer;
    private float timerGame = 300f;
    public static int score = 0;
    public int scoreEnd = 0;
    public static int food;
    public GameObject End;
    public GameObject food1;
    public GameObject food2;
    public GameObject food3;
    public GameObject food4;
    public GameObject food5;
    public GameObject food6;
    public void Start()
    {
      food = Random.Range(1, 7);
    }
    public IEnumerator clear()
    {
        food1.SetActive(false);
        food2.SetActive(false);
        food3.SetActive(false);
        food4.SetActive(false);
        food5.SetActive(false);
        food6.SetActive(false);

        yield break;
    }
    public void Update()
    {
        scoreEnd = score;
        if (timerGame >= 0)
        {
            timerGame -= Time.deltaTime;
        }
        else
        {
           End.SetActive(true);
        }

        if (food == 1)
        {
            StartCoroutine(clear());
            food1.SetActive(true);
        }
        else if (food == 2)
        {
            StartCoroutine(clear());
            food2.SetActive(true);
        }
        else if (food == 3)
        {
            StartCoroutine(clear());
            food3.SetActive(true);
        }
        else if (food == 4)
        {
            StartCoroutine(clear());
            food4.SetActive(true);
        }
        else if (food == 5)
        {
            StartCoroutine(clear());
            food5.SetActive(true);
        }
        else if (food == 6)
        {
            StartCoroutine(clear());
            food6.SetActive(true);
        }
        ScoreGameEnd.text = scoreEnd.ToString();
        ScoreGame.text = score.ToString();
        timer.text = timerGame.ToString("F0");

    }
}

