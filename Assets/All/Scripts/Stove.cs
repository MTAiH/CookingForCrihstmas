using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Stove : MonoBehaviour
{
    public AudioSource Yes;
    public AudioClip YesSound;
    public AudioClip NoSound;
    public float timer = 5f;
    [SerializeField] Text timetext;
    public GameObject SugarImage;
    public GameObject ChocolateImage;
    public GameObject DoughImage;
    private int slot = 0;
    public void SelectIngredientForStove(int ingredientID)
    {
        if (timer == 5f)
        {
            if (ingredientID == 1 && ResourseAdd.SugarScore >= 1)
            {
                slot = ingredientID;
                ResourseAdd.SugarScore--;
                SugarImage.SetActive(true);
                StartCoroutine(Craft());
            }
            else if (ingredientID == 2 && ResourseAdd.ChocolateScore >= 1)
            {
                slot = ingredientID;
                ResourseAdd.ChocolateScore--;
                ChocolateImage.SetActive(true);
                StartCoroutine(Craft());
            }
            else if (ingredientID == 3 && ResourseAdd.DoughScore >= 1)
            {
                slot = ingredientID;
                ResourseAdd.DoughScore--;
                DoughImage.SetActive(true);
                StartCoroutine(Craft());
            }
        }
    }

    IEnumerator Craft()
    {
        if (slot == 0) yield break; 
        while (timer > 0f)
        {
            timer -= Time.deltaTime;
            yield return null;
        }
        if ((slot == 1 && ShopScoreAndTimer.food == 4) ||
            (slot == 2 && ShopScoreAndTimer.food == 5) ||
            (slot == 3 && ShopScoreAndTimer.food == 6))
        {
            Yes.PlayOneShot(YesSound);
            ShopScoreAndTimer.score += 1;
            ShopScoreAndTimer.food = UnityEngine.Random.Range(1, 7);
        }
        else
        {
            Yes.PlayOneShot(NoSound);
        }
        timer = 5f;
        slot = 0;
        SugarImage.SetActive(false);
        ChocolateImage.SetActive(false);
        DoughImage.SetActive(false);
    }

    public void Update()
    {
       timetext.text = timer.ToString("F0") + " s ";
    }
}
