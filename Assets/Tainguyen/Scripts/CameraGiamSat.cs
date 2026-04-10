using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class CameraGiamSat : MonoBehaviour
{
    [Header("1. Cài Đặt Quét (Xoay)")]
    [Tooltip("Góc quét mỗi bên so với hướng gốc (Ví dụ 30 độ thì tổng quét là 60)")]
    public float gocQuetMax = 30f;
    public float tocDoQuet = 1.0f;

    [Header("2. Cài Đặt Tầm Nhìn")]
    public float banKinh = 8f;
    [Range(0, 360)]
    public float gocNhin = 60f;
    public int soLuongTia = 50;

    [Header("3. Cài Đặt Layer")]
    public LayerMask layerPlayer;
    public LayerMask layerVatCan;

    [Header("4. Hiệu Ứng & Kết Nối")]
    public DangerFlash hieuUngChopDo;
    public GameManager quanLyGame;
    public Color mauAnToan = new Color(0, 1, 1, 0.3f);
    public Color mauBaoDong = new Color(1, 0, 0, 0.5f);

    private Mesh mesh;
    private MeshRenderer meshRenderer;
    private float gocGoc;
    private bool daThua = false;

    void Start()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();
        mesh = new Mesh();
        meshFilter.mesh = mesh;

        // Tạo material mới để đổi màu độc lập
        Material mat = new Material(Shader.Find("Sprites/Default"));
        mat.color = mauAnToan;
        meshRenderer.material = mat;

        // Lấy góc xoay hiện tại bạn chỉnh bằng tay trong Unity làm tâm
        gocGoc = transform.localEulerAngles.z;
    }

    // Thay đoạn Update cũ bằng đoạn này
    void Update()
    {
        if (daThua) return;

        // Dùng Sin giúp chuyển động mượt và luôn lấy gocGoc làm tâm
        // steering sẽ dao động đều từ -gocQuetMax đến +gocQuetMax
        float steering = Mathf.Sin(Time.time * tocDoQuet) * gocQuetMax;

        // Gán trực tiếp góc xoay
        transform.localRotation = Quaternion.Euler(0, 0, gocGoc + steering);

        VeTamNhin();
        KiemTraPhatHien();
    }
    void VeTamNhin()
    {
        List<Vector3> diemVe = new List<Vector3>();
        float gocMoiBuoc = gocNhin / soLuongTia;
        float gocHienTai = transform.eulerAngles.z + (gocNhin / 2);

        diemVe.Add(Vector3.zero);

        for (int i = 0; i <= soLuongTia; i++)
        {
            Vector3 huong = DirFromAngle(gocHienTai, true);
            RaycastHit2D hit = Physics2D.Raycast(transform.position, huong, banKinh, layerVatCan);

            if (hit.collider != null)
                diemVe.Add(transform.InverseTransformPoint(hit.point));
            else
                diemVe.Add(transform.InverseTransformPoint(transform.position + huong * banKinh));

            gocHienTai -= gocMoiBuoc;
        }
        CapNhatMesh(diemVe);
    }

    void KiemTraPhatHien()
    {
        Collider2D[] playerTrongTam = Physics2D.OverlapCircleAll(transform.position, banKinh, layerPlayer);

        foreach (var player in playerTrongTam)
        {
            Vector3 huongDenPlayer = (player.transform.position - transform.position).normalized;
            float khoangCach = Vector2.Distance(transform.position, player.transform.position);

            if (Vector3.Angle(transform.up, huongDenPlayer) < gocNhin / 2f)
            {
                RaycastHit2D hitVatCan = Physics2D.Raycast(transform.position, huongDenPlayer, khoangCach, layerVatCan);
                if (hitVatCan.collider == null)
                {
                    KichHoatBaoDong();
                    break;
                }
            }
        }
    }

    void KichHoatBaoDong()
    {
        if (daThua) return;
        daThua = true;

        // ĐÃ SỬA: Thêm .color để gán màu chính xác
        meshRenderer.material.color = mauBaoDong;

        if (hieuUngChopDo != null) hieuUngChopDo.StartFlashing();

        if (quanLyGame != null)
            quanLyGame.HienBangThua("BỊ CAMERA QUAY TRÚNG RỒI!\nCẩn thận hơn nhé.");
    }

    void CapNhatMesh(List<Vector3> points)
    {
        Vector3[] vertices = points.ToArray();
        mesh.Clear();
        mesh.vertices = vertices;
        List<int> tris = new List<int>();
        for (int i = 1; i < vertices.Length - 1; i++)
        {
            tris.Add(0); tris.Add(i); tris.Add(i + 1);
        }
        mesh.triangles = tris.ToArray();
        mesh.RecalculateNormals();
    }

    public Vector3 DirFromAngle(float angleInDegrees, bool angleIsGlobal)
    {
        if (!angleIsGlobal) angleInDegrees += transform.eulerAngles.z;
        return new Vector3(-Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), Mathf.Cos(angleInDegrees * Mathf.Deg2Rad), 0);
    }
}