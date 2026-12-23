using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
public class ResourseAdd : MonoBehaviour
{
    [SerializeField]  public static int SugarScore = 0;
    public static int ChocolateScore = 0;
    public static int DoughScore = 0;
    private int Sugar = 0;
    private int Chocolate = 0;
    private int Dough = 0;
    [SerializeField] Text SugarClickText;
    [SerializeField] Text ChocolateClickText;
    [SerializeField] Text DoughClickText;
    [SerializeField] Text SugarText;
    [SerializeField] Text ChocolateText;
    [SerializeField] Text DoughText;
    public void AddSugar()
    {
        Sugar++;
        if (Sugar >= 10)
        {
            Sugar -= 10;
            if (SugarScore >= 99)
            {

            }
            else 
            {
                SugarScore++;
            }
        }
    }
    public void AddChocolate()
    {
        Chocolate++;
        if (Chocolate >= 10)
        {
            Chocolate -= 10;
            if (ChocolateScore >= 99)
            {

            }
            else
            {
                ChocolateScore++;
            }
        }
    }
    public void AddDough()
    {
        Dough++;
        if (Dough >= 10)
        {
            Dough -= 10;
            if (DoughScore >= 99)
            {

            }
            else
            {
                DoughScore++;
            }
        }
    }
    public void Update()
    {
        SugarClickText.text = Sugar + "/10 ";
        ChocolateClickText.text = Chocolate + "/10 ";
        DoughClickText.text = Dough + "/10 ";
        SugarText.text = SugarScore + "x";
        ChocolateText.text = ChocolateScore + "x";
        DoughText.text = DoughScore + "x";
    }
}
