
using UnityEngine;
using UnityEngine.Audio;

public class PanelsSugar : MonoBehaviour
{
    private int slot1 = 0;
    private int slot2 = 0;
    public AudioSource Yes;
    public AudioClip YesSound;
    public AudioClip NoSound;
    public GameObject SugarImageSlot1;
    public GameObject ChocolateImageSlot1;
    public GameObject DoughImageSlot1;
    public GameObject SugarImageSlot2;
    public GameObject ChocolateImageSlot2;
    public GameObject DoughImageSlot2;
    public void SelectIngredient(int ingredientID)
    {
        if (slot1 == 0)
        {
            if (ingredientID == 1 && ResourseAdd.SugarScore >= 1)
            {
                slot1 = ingredientID;
                ResourseAdd.SugarScore--;
                SugarImageSlot1.SetActive(true);
            }
            else if (ingredientID == 2 && ResourseAdd.ChocolateScore >= 1)
            {
                slot1 = ingredientID;
                ResourseAdd.ChocolateScore--;
                ChocolateImageSlot1.SetActive(true);
            }
            else if (ingredientID == 3 && ResourseAdd.DoughScore >= 1)
            {
                slot1 = ingredientID;
                ResourseAdd.DoughScore--;
                DoughImageSlot1.SetActive(true);
            }

        }

        else if (slot2 == 0 && slot1 != ingredientID)
        {
            if (ingredientID == 1 && ResourseAdd.SugarScore >= 1)
            {
                slot2 = ingredientID;
                ResourseAdd.SugarScore--;
                SugarImageSlot2.SetActive(true);
            }
            else if (ingredientID == 2 && ResourseAdd.ChocolateScore >= 1)
            {
                slot2 = ingredientID;
                ResourseAdd.ChocolateScore--;
                ChocolateImageSlot2.SetActive(true);
            }
            else if (ingredientID == 3 && ResourseAdd.DoughScore >= 1)
            {
                slot2 = ingredientID;
                ResourseAdd.DoughScore--;
                DoughImageSlot2.SetActive(true);
            }
        }
    }
    public void Craft()
    {
        if (slot1 == 0 && slot2 == 0) return;

        if (slot1 + slot2 == 3)
        {
            if (ShopScoreAndTimer.food == 1)
            {
                ShopScoreAndTimer.score += 1;
                ShopScoreAndTimer.food = Random.Range(1, 7); 

                Yes.PlayOneShot(YesSound);
            }
            else
            {
                Yes.PlayOneShot(NoSound);
            }
        }
        else if (slot1 + slot2 == 4)
        {
            if (ShopScoreAndTimer.food == 2)
            {
                ShopScoreAndTimer.score += 1;
                ShopScoreAndTimer.food = Random.Range(1, 7);
                Yes.PlayOneShot(YesSound);

            }
            else
            {
                Yes.PlayOneShot(NoSound);
            }
        }
        else if (slot1 + slot2 == 5)
        {
            if (ShopScoreAndTimer.food == 3)
            {
                ShopScoreAndTimer.score += 1;
                ShopScoreAndTimer.food = Random.Range(1, 7);
                Yes.PlayOneShot(YesSound);
            }
            else
            {
                Yes.PlayOneShot(NoSound);
            }
        }
        slot1 = 0;
        slot2 = 0;
        SugarImageSlot1.SetActive(false);
        ChocolateImageSlot1.SetActive(false);
        DoughImageSlot1.SetActive(false);
        SugarImageSlot2.SetActive(false);
        ChocolateImageSlot2.SetActive(false);
        DoughImageSlot2.SetActive(false);
    }
}
