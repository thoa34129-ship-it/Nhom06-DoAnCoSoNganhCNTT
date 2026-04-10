using UnityEngine;
using System.Collections;

public class QuanLyCua : MonoBehaviour
{
    [Header("Cài Đặt Loại Cửa")]
    [Tooltip("Tích vào đây NẾU cửa này bị khóa. Bỏ tích nếu là cửa tự động mở.")]
    public bool laCuaKhoa = false;

    [Header("Cài Đặt Lockpick")]
    [Tooltip("Tích vào đây NẾU cửa này ĐẶC BIỆT: Bắt buộc dùng Lockpick, không nhận Chìa Khóa")]
    public bool cuaCanLockpick = false;
    public MinigameCachKhoa scriptMinigame;

    public KeyCode phimMoCua = KeyCode.E;

    [Header("Giao Diện Ổ Khóa & Âm Thanh")]
    public GameObject uiOKhoa;
    public AudioClip amThanhMoCua;

    private bool playerOTrongVung = false;
    private Renderer hinhAnhCua;
    private Collider2D vatCanCua;
    private bool dangMoCua = false;

    void Start()
    {
        hinhAnhCua = GetComponent<Renderer>();
        Collider2D[] cacCollider = GetComponents<Collider2D>();
        foreach (Collider2D col in cacCollider)
        {
            if (!col.isTrigger) { vatCanCua = col; break; }
        }
        if (!laCuaKhoa && vatCanCua != null) vatCanCua.enabled = false;
        if (uiOKhoa != null) uiOKhoa.SetActive(false);
    }

    void Update()
    {
        if (laCuaKhoa && playerOTrongVung && Input.GetKeyDown(phimMoCua) && !dangMoCua)
        {
            
            if (cuaCanLockpick)
            {
                GoiMinigameCayKhoa();
            }
           
            else
            {
               
                if (GameManager.soLuongChiaKhoa > 0)
                {
                    KiemTraChiaKhoa();
                }
                
                else if (GameManager.soLuongLockpick > 0)
                {
                    Debug.Log("Hết chìa khóa! Đành phải lôi Lockpick ra cạy vậy...");
                    GoiMinigameCayKhoa();
                }
              
                else
                {
                    Debug.Log("Cửa khóa cẩn thận rồi. Cần tìm Chìa Khóa hoặc dụng cụ cạy cửa!");
                }
            }
        }
    }

 
    void KiemTraChiaKhoa()
    {
        Debug.Log("Đang dùng chìa khóa... Đợi 2 giây!");
        StartCoroutine(TienTrinhMoCuaBangChia());
    }

    private IEnumerator TienTrinhMoCuaBangChia()
    {
        dangMoCua = true;
        if (amThanhMoCua != null) AudioSource.PlayClipAtPoint(amThanhMoCua, Camera.main.transform.position);

        yield return new WaitForSeconds(2f); 

        GameManager.soLuongChiaKhoa--;
        if (GameManager.soLuongChiaKhoa <= 0 && GameManager.instance.hinhChiaKhoaUI != null)
        {
            GameManager.instance.hinhChiaKhoaUI.SetActive(false);
        }
        XyLyXoaVatTheCua();
    }

    void GoiMinigameCayKhoa()
    {
        if (GameManager.soLuongLockpick > 0)
        {
            Debug.Log("Bắt đầu cạy khóa...");
            dangMoCua = true;
            if (scriptMinigame != null) scriptMinigame.KhoiDongMinigame(this);
            else Debug.LogError("Chưa kéo Panel Minigame vào Cửa!");
        }
        else
        {
            Debug.Log("Bạn không có dụng cụ để cạy!");
        }
    }

   
    public void MoCuaThanhCongTuMinigame()
    {
        StartCoroutine(TienTrinhMoCuaSauMinigame());
    }

 
    private IEnumerator TienTrinhMoCuaSauMinigame()
    {
        Debug.Log("Cạy khóa thành công! Đang xoay chốt cửa...");

       
        if (amThanhMoCua != null)
        {
            AudioSource.PlayClipAtPoint(amThanhMoCua, Camera.main.transform.position);
        }

      
        yield return new WaitForSeconds(1.5f);

        XyLyXoaVatTheCua();
    }

    public void ThatBaiMinigame()
    {
        dangMoCua = false;
        Debug.Log("Thất bại. Nhấn E để thử lại.");
    }

    void XyLyXoaVatTheCua()
    {
        if (uiOKhoa != null) uiOKhoa.SetActive(false);
        laCuaKhoa = false;
        if (vatCanCua != null) vatCanCua.enabled = false;
        if (hinhAnhCua != null) hinhAnhCua.enabled = false;
        dangMoCua = false;
        Debug.Log("Cửa đã mở!");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOTrongVung = true;
            if (!laCuaKhoa) { if (hinhAnhCua != null) hinhAnhCua.enabled = false; }
            else { if (uiOKhoa != null) uiOKhoa.SetActive(true); }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOTrongVung = false;
            if (!laCuaKhoa) { if (hinhAnhCua != null) hinhAnhCua.enabled = true; }
            else { if (uiOKhoa != null && !dangMoCua) uiOKhoa.SetActive(false); }
        }
    }
}