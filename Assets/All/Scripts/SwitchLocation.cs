using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Rendering.DebugUI;


public class SwitchLocation : MonoBehaviour
{
    public GameObject Location;
    public GameObject ButtonBack;
    public GameObject menu;
    public void closeLocation()
    {
        Location.SetActive(false);
        ButtonBack.SetActive(true);
    }
    public void OpenLocation()
    {
        Location.SetActive(true);
        ButtonBack.SetActive(false);
    }
    public void Openmenu()
    {
        menu.SetActive(!menu.activeSelf);
        if (menu == menu.activeSelf)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }
    public void InMenu()
    {
        SceneManager.LoadScene(0);
    }    
}