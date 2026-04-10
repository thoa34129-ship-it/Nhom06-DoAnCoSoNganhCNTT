using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class QuanLyNhac : MonoBehaviour
{
   
    public static QuanLyNhac instance;

    [Header("Bỏ file nhạc (.mp3, .wav) vào đây")]
    public AudioClip nhacMenu;
    public AudioClip nhacTrongGame;

    private AudioSource loaNhacNen;

    void Awake()
    {
       
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject); 
            return;
        }

        loaNhacNen = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        
        SceneManager.sceneLoaded += KiemTraSceneDeDoiNhac;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= KiemTraSceneDeDoiNhac;
    }

    void KiemTraSceneDeDoiNhac(Scene scene, LoadSceneMode mode)
    {
      
        if (scene.name == "MenuChinh")
        {
            DoiNhac(nhacMenu);
        }
        else 
        {
            DoiNhac(nhacTrongGame);
        }
    }

    void DoiNhac(AudioClip nhacMoi)
    {
       
        if (loaNhacNen.clip == nhacMoi) return;

      
        loaNhacNen.clip = nhacMoi;
        loaNhacNen.Play();
    }
}