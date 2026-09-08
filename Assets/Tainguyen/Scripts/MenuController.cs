using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuController : MonoBehaviour
{
    public GameObject bangPause;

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
        Application.Quit();
    }

    public void BamTamDung()
    {
        Time.timeScale = 0f;
        bangPause.SetActive(true);
    }

    public void BamTiepTuc()
    {
        Time.timeScale = 1f;
        bangPause.SetActive(false);
    }

    public void VeMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuChinh");
    }

    public void XoaDuLieuGame()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Debug.Log("Đã xóa sạch dữ liệu!");
    }
}