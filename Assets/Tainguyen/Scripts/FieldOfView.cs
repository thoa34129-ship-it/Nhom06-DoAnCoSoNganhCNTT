using UnityEngine;
using System.Collections.Generic;

public class FieldOfView : MonoBehaviour
{
    [Header("1. Cài đặt Tầm Nhìn")]
    public float banKinh = 5f;
    [Range(0, 360)]
    public float gocNhin = 90f;
    public int soLuongTia = 50;

    [Header("2. Cài đặt Layer (QUAN TRỌNG)")]
   
    public LayerMask layerPlayer;

  
    public LayerMask layerVatCanVez;


    public LayerMask layerChiLaTuong;

    [Header("3. Màu sắc")]
    public Color mauAnToan = new Color(0, 1, 0, 0.3f);
    public Color mauBaoDong = new Color(1, 0, 0, 0.3f);


    private Mesh mesh;
    private MeshRenderer meshRenderer;

    [HideInInspector]
    public bool nhinThayPlayer = false;

    void Start()
    {
    
        MeshFilter meshFilter = gameObject.GetComponent<MeshFilter>();
        if (meshFilter == null) meshFilter = gameObject.AddComponent<MeshFilter>();

        meshRenderer = gameObject.GetComponent<MeshRenderer>();
        if (meshRenderer == null) meshRenderer = gameObject.AddComponent<MeshRenderer>();

        mesh = new Mesh();
        meshFilter.mesh = mesh;

        Material mat = new Material(Shader.Find("Sprites/Default"));
        mat.color = mauAnToan;
        meshRenderer.material = mat;
    }

    void LateUpdate()
    {
        VeTamNhin();
        KiemTraPhatHien();
    }

   
    void VeTamNhin()
    {
        List<Vector3> diemVe = new List<Vector3>();
        int soTia = soLuongTia;
        float gocHienTai = transform.eulerAngles.z + (gocNhin / 2);
        float gocMoiBuoc = gocNhin / soTia;

        diemVe.Add(Vector3.zero);

        for (int i = 0; i <= soTia; i++)
        {
            Vector3 huong = DirFromAngle(gocHienTai, true);
            RaycastHit2D hit = Physics2D.Raycast(transform.position, huong, banKinh, layerVatCanVez);

            if (hit.collider != null)
            {
                diemVe.Add(transform.InverseTransformPoint(hit.point));
            }
            else
            {
                diemVe.Add(transform.InverseTransformPoint(transform.position + huong * banKinh));
            }
            gocHienTai -= gocMoiBuoc;
        }
        CapNhatMesh(diemVe);
    }


    void KiemTraPhatHien()
    {
        Collider2D[] playerTrongTam = Physics2D.OverlapCircleAll(transform.position, banKinh, layerPlayer);

        nhinThayPlayer = false;
        meshRenderer.material.color = mauAnToan;

        foreach (var player in playerTrongTam)
        {
            Vector3 huongDenPlayer = (player.transform.position - transform.position).normalized;
            float khoangCach = Vector3.Distance(transform.position, player.transform.position);

            if (Vector3.Angle(transform.up, huongDenPlayer) < gocNhin / 2f)
            {
  
                if (!Physics2D.Raycast(transform.position, huongDenPlayer, khoangCach, layerChiLaTuong))
                {
              
                    nhinThayPlayer = true;
                    meshRenderer.material.color = mauBaoDong;
                    break; 
                }
            }
        }
    }

 
    void CapNhatMesh(List<Vector3> points)
    {
        Vector3[] vertices = points.ToArray();
        int[] triangles = new int[(points.Count - 1) * 3];

        for (int i = 0; i < points.Count - 1; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }

        mesh.Clear();
        mesh.vertices = vertices;

        List<int> tris = new List<int>();
        for (int i = 1; i < vertices.Length - 1; i++)
        {
            tris.Add(0);
            tris.Add(i);
            tris.Add(i + 1);
        }
        mesh.triangles = tris.ToArray();
    }

    public Vector3 DirFromAngle(float angleInDegrees, bool angleIsGlobal)
    {
        if (!angleIsGlobal) angleInDegrees += transform.eulerAngles.z;
        return new Vector3(-Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), Mathf.Cos(angleInDegrees * Mathf.Deg2Rad), 0);
    }
}