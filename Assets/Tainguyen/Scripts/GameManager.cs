using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

 
    [Header("Quản lý Lockpick")]
    public static int soLuongLockpick = 0;
    public GameObject hinhLockpickUI;
    public GameObject khungThongBaoLockpickUI; 
    

    [Header("Quản lý Chìa Khóa")]
    public static int soLuongChiaKhoa = 0;
    public GameObject hinhChiaKhoaUI;
    public GameObject khungThongBaoUI; 

    [Header("Cài Đặt Luật Chơi")]
    public int tongSoDoTrongMap = 5;
    public int soDoToiThieu = 2;

    [Header("Cài Đặt Thời Gian (Tính bằng Giây)")]
    public float gioiHan3Sao = 30f;
    public float gioiHan2Sao = 50f;

    [Header("Giao Diện (UI)")]
    public TextMeshProUGUI txtSoDo;

    [Header("Phần Thắng / Thua")]
    public GameObject uiThangCuoc;
    public TextMeshProUGUI txtThongBaoThang;
    public GameObject uiThuaCuoc;
    public TextMeshProUGUI txtThongBaoThua;

    [Header("Sao Vàng")]
    public GameObject[] saoVang;

    public int soDoHienTai = 0;
    private float thoiGianChoi = 0;
    private bool daKetThuc = false;

    void Awake()
    {
        instance = this;
        Time.timeScale = 1;
    }

    void Start()
    {
        ItemPickup[] danhSachDo = FindObjectsOfType<ItemPickup>();
        tongSoDoTrongMap = 0;

        foreach (ItemPickup doVat in danhSachDo)
        {
            
            if (doVat.laChiaKhoa == false && doVat.laLockpick == false)
            {
                tongSoDoTrongMap++;
            }
        }
        CapNhatText();

        soLuongChiaKhoa = 0;
        if (hinhChiaKhoaUI != null) hinhChiaKhoaUI.SetActive(false);
        if (khungThongBaoUI != null) khungThongBaoUI.SetActive(false);

      
        soLuongLockpick = 0;
        if (hinhLockpickUI != null) hinhLockpickUI.SetActive(false);
        if (khungThongBaoLockpickUI != null) khungThongBaoLockpickUI.SetActive(false);
    }

    void Update()
    {
        if (!daKetThuc) thoiGianChoi += Time.deltaTime;
    }


    public void HienThongBaoNhatLockpick()
    {
        if (khungThongBaoLockpickUI != null)
        {
            khungThongBaoLockpickUI.SetActive(true);
            StartCoroutine(TatThongBaoLockpickSau(1f));
        }
    }

    private IEnumerator TatThongBaoLockpickSau(float thoiGianChet)
    {
        yield return new WaitForSeconds(thoiGianChet);
        if (khungThongBaoLockpickUI != null)
        {
            khungThongBaoLockpickUI.SetActive(false);
        }
    }

  
    public void HienThongBaoNhatKhoa()
    {
        if (khungThongBaoUI != null)
        {
            khungThongBaoUI.SetActive(true);
            StartCoroutine(TatThongBaoSau(1f));
        }
    }

    private IEnumerator TatThongBaoSau(float thoiGianChet)
    {
        yield return new WaitForSeconds(thoiGianChet);
        if (khungThongBaoUI != null)
        {
            khungThongBaoUI.SetActive(false);
        }
    }

    public void CongDiem()
    {
        soDoHienTai++;
        CapNhatText();
    }

    void CapNhatText()
    {
        if (txtSoDo != null)
            txtSoDo.text = "ĐỒ VẬT: " + soDoHienTai + "/" + tongSoDoTrongMap;
    }

    public void KetThucManChoi()
    {
        if (daKetThuc) return;
        daKetThuc = true;
        Time.timeScale = 0;

        if (soDoHienTai < soDoToiThieu)
        {
            HienBangThua("THẤT BẠI!\nBạn cần chôm ít nhất " + soDoToiThieu + " món.");
            return;
        }

        if (uiThangCuoc != null) uiThangCuoc.SetActive(true);

        int soSao = TinhSaoTheoThoiGian();
        HienThiSao(soSao);

        if (txtThongBaoThang != null)
        {
            string danhGia = "";
            if (soSao == 3) danhGia = "TUYỆT VỜI!";
            else if (soSao == 2) danhGia = "KHÁ TỐT!";
            else danhGia = "QUÁ CHẬM!";

            txtThongBaoThang.text = danhGia + "\nThời gian: " + Mathf.Round(thoiGianChoi) + "s";
        }

        LuuGame(soSao);
    }

    int TinhSaoTheoThoiGian()
    {
        if (soDoHienTai < tongSoDoTrongMap)
        {
            return 1;
        }

        if (thoiGianChoi <= gioiHan3Sao) return 3;
        else if (thoiGianChoi <= gioiHan2Sao) return 2;
        else return 1;
    }

    public void HienBangThua(string lyDo)
    {
        if (daKetThuc) return;
        daKetThuc = true;
        Time.timeScale = 0;

        if (uiThuaCuoc != null) uiThuaCuoc.SetActive(true);

        if (txtThongBaoThua != null) txtThongBaoThua.text = lyDo;
    }

    void HienThiSao(int soSao)
    {
        for (int i = 0; i < saoVang.Length; i++)
        {
            if (saoVang[i] != null) saoVang[i].SetActive(false);
        }
        for (int i = 0; i < soSao; i++)
        {
            if (i < saoVang.Length && saoVang[i] != null) saoVang[i].SetActive(true);
        }
    }

    void LuuGame(int soSao)
    {
        string tenManHienTai = SceneManager.GetActiveScene().name;

        Debug.Log("Đang lưu game cho màn: " + tenManHienTai);

        if (soSao > PlayerPrefs.GetInt(tenManHienTai + "_Stars", 0))
            PlayerPrefs.SetInt(tenManHienTai + "_Stars", soSao);

        if (tenManHienTai == "Map1")
        {
            PlayerPrefs.SetInt("Map2_Unlocked", 1);
            Debug.Log("--> Đã mở khóa Map 2!");
        }
        else if (tenManHienTai == "Map2")
        {
            PlayerPrefs.SetInt("Map3_Unlocked", 1);
            Debug.Log("--> Đã mở khóa Map 3!");
        }
        else if (tenManHienTai == "Map3")
        {
            PlayerPrefs.SetInt("Map4_Unlocked", 1);
            Debug.Log("--> Đã mở khóa Map 4!");
        }
        else if (tenManHienTai == "Map4")
        {
    
            Debug.Log("--> Hoàn thành Map 4! Phá đảo game!");
        }
        
        else
        {
            Debug.LogWarning("Tên màn chơi [" + tenManHienTai + "] không khớp với code nên không mở khóa map tiếp theo.");
        }

        PlayerPrefs.Save();
    }
   

    public void ChoiLaiTuDau()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VeManHinhChonMap()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MapSelect");
    }
}