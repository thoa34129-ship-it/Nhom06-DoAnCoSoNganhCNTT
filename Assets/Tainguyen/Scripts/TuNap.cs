using UnityEngine;

public class TuNap : MonoBehaviour
{
    [Header("1. Cài Đặt")]
    public KeyCode phimTuongTac = KeyCode.E;
    public Transform viTriDungNap;

    [Header("2. Giao Diện")]
    public GameObject nutGoiY;
    private GameObject hieuUngKhoi;

    [Header("3. Player (Tự tìm)")]
    public GameObject player;
    public MonoBehaviour scriptDiChuyen;

    private bool oTrongVungKichHoat = false;
    private bool dangNap = false;
    private SpriteRenderer playerAnh;
    private Collider2D playerVaCham;
    private Rigidbody2D playerRB;
    private RigidbodyConstraints2D constraintGoc;

    void Start()
    {
     
        if (player == null) player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            playerAnh = player.GetComponent<SpriteRenderer>();
            playerVaCham = player.GetComponent<Collider2D>();
            playerRB = player.GetComponent<Rigidbody2D>();

            if (scriptDiChuyen == null) scriptDiChuyen = player.GetComponent<MonoBehaviour>();
            if (playerRB) constraintGoc = playerRB.constraints;

            Transform khoiTimThay = player.transform.Find("HieuUngKhoi");
            if (khoiTimThay != null)
            {
                hieuUngKhoi = khoiTimThay.gameObject;
                hieuUngKhoi.SetActive(false); 
            }
            else
            {
                Debug.LogError("LỖI: Không tìm thấy object tên 'HieuUngKhoi' trong Player!");
            }
        }

        if (nutGoiY != null) nutGoiY.SetActive(false);
    }

    void Update()
    {
        if ((oTrongVungKichHoat || dangNap) && Input.GetKeyDown(phimTuongTac))
        {
            if (!dangNap) VaoTu();
            else RaTu();
        }
    }

    void VaoTu()
    {
        dangNap = true;
        BatHieuUng(); 

       
        if (viTriDungNap != null) player.transform.position = viTriDungNap.position;
        else player.transform.position = transform.position;

     
        if (playerRB)
        {
            playerRB.velocity = Vector2.zero;
            playerRB.constraints = RigidbodyConstraints2D.FreezeAll;
        }

     
        if (playerAnh) playerAnh.enabled = false;

        if (playerVaCham) playerVaCham.enabled = false;
        if (scriptDiChuyen) scriptDiChuyen.enabled = false;
        if (nutGoiY != null) nutGoiY.SetActive(false);
    }

    void RaTu()
    {
        dangNap = false;
        BatHieuUng(); 

        if (playerRB) playerRB.constraints = constraintGoc;

        if (playerAnh) playerAnh.enabled = true;
        if (playerVaCham) playerVaCham.enabled = true;
        if (scriptDiChuyen) scriptDiChuyen.enabled = true;
        if (nutGoiY != null) nutGoiY.SetActive(true);
    }

    void BatHieuUng()
    {
        if (hieuUngKhoi != null)
        {
            hieuUngKhoi.SetActive(true);

            CancelInvoke("TatHieuUng");
            Invoke("TatHieuUng", 0.5f);
        }
    }

    void TatHieuUng()
    {
        if (hieuUngKhoi != null)
        {
            hieuUngKhoi.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) { oTrongVungKichHoat = true; if (!dangNap && nutGoiY) nutGoiY.SetActive(true); }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) { oTrongVungKichHoat = false; if (nutGoiY) nutGoiY.SetActive(false); }
    }
}