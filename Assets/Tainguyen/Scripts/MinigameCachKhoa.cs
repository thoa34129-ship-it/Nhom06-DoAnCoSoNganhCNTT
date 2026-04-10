using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MinigameCachKhoa : MonoBehaviour
{
    [Header("Giao Diện")]
    public RectTransform uiCaiKim;
    public RectTransform uiCayBeKhoa;

    [Header("Căn Chỉnh Hình Ảnh")]
    public float gocLechKim = 90f;
    [Tooltip("Tích vào nếu muốn ổ khóa bẻ sang Trái. Bỏ tích sẽ bẻ sang Phải")]
    public bool xoaySangTrai = true;

    [Header("Độ Khó Minigame")]
    public float tocDoChuot = 3f;
    public float tocDoBe = 150f;
    public float saiSoDiemChet = 10f;
    public float doNhayCamGiac = 0.8f;

    private float gocHienTai = 0f;
    private float gocDiemChet = 0f;
    private float gocBeHienTai = 0f;

    private bool dangRung = false;
    private bool daMoThanhCong = false;
    private QuanLyCua cuaDangTuongTac;

    void OnEnable()
    {

        gocDiemChet = Random.Range(-80f, 80f);
        gocHienTai = 0f;
        gocBeHienTai = 0f;

        daMoThanhCong = false;
        dangRung = false;

        if (uiCaiKim != null) uiCaiKim.localEulerAngles = new Vector3(0, 0, gocLechKim);
        if (uiCayBeKhoa != null) uiCayBeKhoa.localEulerAngles = Vector3.zero;
    }

    void Update()
    {
        if (daMoThanhCong || uiCaiKim == null || uiCayBeKhoa == null) return;


        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ThoatMinigame();
            return;
        }


        if (!Input.GetKey(KeyCode.Space) && !dangRung)
        {
            float diChuyenChuot = Input.GetAxis("Mouse X");
            gocHienTai -= diChuyenChuot * tocDoChuot;
            gocHienTai = Mathf.Clamp(gocHienTai, -90f, 90f);
            uiCaiKim.localEulerAngles = new Vector3(0, 0, gocHienTai + gocLechKim);
        }


        if (Input.GetKey(KeyCode.Space) && !dangRung)
        {
            XuLyBeKhoa();
        }
        else if (!daMoThanhCong)
        {

            gocBeHienTai = Mathf.Lerp(gocBeHienTai, 0, Time.deltaTime * 10f);
            CapNhatGocXoayOKhoa(gocBeHienTai);
        }
    }

    void XuLyBeKhoa()
    {
        float khoangCach = Mathf.Abs(gocHienTai - gocDiemChet);


        float gocToiDaCoTheXoay = 90f - (khoangCach / saiSoDiemChet * 90f * doNhayCamGiac);
        gocToiDaCoTheXoay = Mathf.Clamp(gocToiDaCoTheXoay, 5f, 90f);

        if (khoangCach <= saiSoDiemChet) gocToiDaCoTheXoay = 90f;

        if (gocBeHienTai < gocToiDaCoTheXoay)
        {

            gocBeHienTai += tocDoBe * Time.deltaTime;
            CapNhatGocXoayOKhoa(gocBeHienTai);

            if (gocBeHienTai >= 90f)
            {
                ThangCuoc();
            }
        }
        else if (gocBeHienTai < 90f)
        {

            StartCoroutine(HieuUngRungKim());
        }
    }


    void CapNhatGocXoayOKhoa(float goc)
    {
        float huong = xoaySangTrai ? 1f : -1f;
        uiCayBeKhoa.localEulerAngles = new Vector3(0, 0, goc * huong);
    }

    IEnumerator HieuUngRungKim()
    {
        dangRung = true;

        Vector3 gocBanDauKim = uiCaiKim.localEulerAngles;

        for (int i = 0; i < 6; i++)
        {
            uiCaiKim.localEulerAngles = gocBanDauKim + new Vector3(0, 0, Random.Range(-5f, 5f));
            yield return new WaitForSeconds(0.03f);
        }
        uiCaiKim.localEulerAngles = gocBanDauKim;

        dangRung = false;
    }

    void ThangCuoc()
    {
        if (daMoThanhCong) return;
        daMoThanhCong = true;
        Debug.Log("MỞ KHÓA THÀNH CÔNG!");
        StartCoroutine(ChoKetThuc());
    }

    IEnumerator ChoKetThuc()
    {

        yield return new WaitForSeconds(0.5f);


        GameManager.soLuongLockpick--;

        cuaDangTuongTac.MoCuaThanhCongTuMinigame();
        gameObject.SetActive(false);
    }


    void ThoatMinigame()
    {
        Debug.Log("Đã hủy cạy khóa.");


        if (cuaDangTuongTac != null)
        {
            cuaDangTuongTac.ThatBaiMinigame();
        }


        gameObject.SetActive(false);
    }

    public void KhoiDongMinigame(QuanLyCua cua)
    {
        cuaDangTuongTac = cua;
        gameObject.SetActive(true);
    }
}