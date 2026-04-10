using Pathfinding;
using UnityEngine;
using System.Collections; 

public class NPC_Controller : MonoBehaviour
{
  
    public enum TrangThai { TuanTra, KiemTraHienTruong, QuanSat, RuotDuoi }
    public TrangThai trangThaiHienTai = TrangThai.TuanTra;
    // ===================================

    [Header("1. Cài đặt chung")]
    public float tocDoDiTuan = 2f;
    public float tocDoDuoi = 4f;

    [Header("Thời gian bỏ cuộc")]
    public float thoiGianKienNhan = 5f;
    private float boDemThoiGian;

    [Header("2. Tuần Tra Nhiều Điểm")]
    public Transform[] danhSachDiemTuanTra;
    private int diemHienTai = 0;
    private int chieuDiTuan = 1;

    [Header("3. Tầm Nhìn")]
    public Transform tamNhinObject;
    public FieldOfView tamNhinCode;
    [Range(-180, 180)]
    public float gocLechTamNhin = -90f;

    [Header("4. Kết nối Game Manager")]
    public GameManager quanLyGame;

    [Header("5. Hiệu Ứng")]
    public DangerFlash dangerFlashEffect;

    [Header("6. Thông báo Game Over")]
    [TextArea]
    public string cauNoiThua = "BỊ TÓM RỒI!\nLần sau nhớ né bảo vệ ra.";

    private Transform mucTieuDiTuan;
    private Transform mucTieuRuotDuoi;
    private Vector3 viTriNghiVan; 
    private Animator npcAnim;

    private AIPath aiPath;

    void Start()
    {
        if (danhSachDiemTuanTra != null && danhSachDiemTuanTra.Length > 0)
        {
            mucTieuDiTuan = danhSachDiemTuanTra[0];
        }

        npcAnim = GetComponent<Animator>();
        boDemThoiGian = thoiGianKienNhan;
        aiPath = GetComponent<AIPath>();
    }

    void Update()
    {
     
        if (tamNhinCode != null)
        {
            if (tamNhinCode.nhinThayPlayer)
            {
                PhatHienKeGian();
                boDemThoiGian = thoiGianKienNhan;
                if (dangerFlashEffect != null) dangerFlashEffect.StartFlashing();
            }
            else
            {
                if (dangerFlashEffect != null) dangerFlashEffect.StopFlashing();

           
                if (trangThaiHienTai == TrangThai.RuotDuoi)
                {
                    boDemThoiGian -= Time.deltaTime;
                    if (boDemThoiGian <= 0)
                    {
                        Debug.Log("Mất dấu rồi, quay lại tuần tra!");
                        trangThaiHienTai = TrangThai.TuanTra;
                        mucTieuRuotDuoi = null;
                    }
                }
            }
        }

       
        switch (trangThaiHienTai)
        {
            case TrangThai.TuanTra:
                XuLyDiTuan();
                break;
            case TrangThai.RuotDuoi:
                XuLyDuoiTheo();
                break;
            case TrangThai.KiemTraHienTruong:
                XuLyKiemTraHienTruong();
                break;
            case TrangThai.QuanSat:
               
                aiPath.destination = transform.position;
                break;
        }

        DongBoHuongNhin(aiPath.desiredVelocity);
    }

    
    public void DenKiemTraViTri(Vector2 viTriBaoDong)
    {
       
        if (trangThaiHienTai == TrangThai.RuotDuoi) return;

        Debug.Log("NPC: Đã nghe báo động! Đang chạy tới kiểm tra.");
        viTriNghiVan = viTriBaoDong;
        trangThaiHienTai = TrangThai.KiemTraHienTruong;
        StopAllCoroutines(); 
    }

    void XuLyKiemTraHienTruong()
    {
        if (aiPath == null) return;

        aiPath.maxSpeed = tocDoDuoi; 
        aiPath.destination = viTriNghiVan;

        
        if (Vector2.Distance(transform.position, viTriNghiVan) < 0.5f)
        {
            StartCoroutine(HanhDongQuanSat5Giay());
        }
    }

    IEnumerator HanhDongQuanSat5Giay()
    {
        trangThaiHienTai = TrangThai.QuanSat;
        Debug.Log("NPC: Đang quan sát tìm dấu vết...");

      
        yield return new WaitForSeconds(5f); 

        Debug.Log("NPC: Không thấy ai, về tuần tra tiếp.");
        trangThaiHienTai = TrangThai.TuanTra; 
    }
   

    void PhatHienKeGian()
    {
       
        if (trangThaiHienTai != TrangThai.RuotDuoi)
        {
            trangThaiHienTai = TrangThai.RuotDuoi;
            StopAllCoroutines();
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) mucTieuRuotDuoi = player.transform;
    }

    void XuLyDiTuan()
    {
        if (danhSachDiemTuanTra == null || danhSachDiemTuanTra.Length == 0 || aiPath == null) return;

        aiPath.maxSpeed = tocDoDiTuan;
        aiPath.destination = mucTieuDiTuan.position;

        if (Vector2.Distance(transform.position, mucTieuDiTuan.position) < 0.5f)
        {
            if (diemHienTai >= danhSachDiemTuanTra.Length - 1) chieuDiTuan = -1;
            else if (diemHienTai <= 0) chieuDiTuan = 1;

            diemHienTai += chieuDiTuan;
            mucTieuDiTuan = danhSachDiemTuanTra[diemHienTai];
        }
    }

    void XuLyDuoiTheo()
    {
        if (mucTieuRuotDuoi != null && aiPath != null)
        {
            aiPath.maxSpeed = tocDoDuoi;
            aiPath.destination = mucTieuRuotDuoi.position;
        }
    }

    void DongBoHuongNhin(Vector3 vanToc)
    {
        if (vanToc.magnitude < 0.01f)
        {
            if (npcAnim != null) { npcAnim.SetFloat("MoveX", 0); npcAnim.SetFloat("MoveY", 0); }
            return;
        }

        if (npcAnim != null)
        {
            Vector3 huongChuan = vanToc.normalized;
            npcAnim.SetFloat("MoveX", huongChuan.x);
            npcAnim.SetFloat("MoveY", huongChuan.y);
        }

        if (tamNhinObject != null)
        {
            float angle = Mathf.Atan2(vanToc.y, vanToc.x) * Mathf.Rad2Deg;
            tamNhinObject.rotation = Quaternion.Euler(0, 0, angle + gocLechTamNhin);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && quanLyGame != null)
        {
            quanLyGame.HienBangThua(cauNoiThua);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && quanLyGame != null)
        {
            quanLyGame.HienBangThua(cauNoiThua);
        }
    }
}