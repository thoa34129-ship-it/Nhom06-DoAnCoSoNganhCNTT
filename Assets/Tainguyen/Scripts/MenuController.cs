using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuController : MonoBehaviour
{
    public void BatDauGame()
    {
        StartCoroutine(ChoMotChutRoiVaoGame());
    }

    IEnumerator ChoMotChutRoiVaoGame()
    {
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("IntroScene");
    }

  
    public void ThoatGame()
    {
        Debug.Log("Đã thoát game!");
        Application.Quit();
    }
}