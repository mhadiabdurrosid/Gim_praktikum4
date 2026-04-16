using UnityEngine;
// using TMPro; // Buka comment ini kalau kamu pakai TextMeshPro untuk UI Score

[RequireComponent(typeof(LineRenderer))] // Otomatis nambahin LineRenderer kalau belum ada
public class HookController : MonoBehaviour
{
    [Header("Pengaturan Kail")]
    public float speed = 3f;           
    public float batasBawahY = -4f;    
    public float batasAtasY = 2f;      

    [Header("Pengaturan Tali (Senar)")]
    public Transform ujungJoran;       // Titik awal senar (di perahu/joran)
    private LineRenderer taliPancing;  // Komponen pembuat garis

    [Header("Skor & Gold")]
    public int totalGold = 0;          
    public int goldPerIkan = 10;       
    // public TextMeshProUGUI goldText; 

    // Status pergerakan kail
    private enum HookState { Turun, Naik }
    private HookState currentState = HookState.Turun;
    
    private GameObject ikanYangDitangkap;

    void Start()
    {
        // Ambil komponen Line Renderer
        taliPancing = GetComponent<LineRenderer>();
        
        // Kita cuma butuh 2 titik: Awal (joran) dan Akhir (kail)
        taliPancing.positionCount = 2; 
    }

    void Update()
    {
        // -----------------------------------------
        // 1. LOGIKA UPDATE VISUAL TALI PANCING
        // -----------------------------------------
        if (ujungJoran != null)
        {
            // Titik 0 selalu diam di ujung joran
            taliPancing.SetPosition(0, ujungJoran.position); 
            // Titik 1 selalu ngikutin posisi kail saat ini
            taliPancing.SetPosition(1, transform.position);  
        }

        // -----------------------------------------
        // 2. LOGIKA PERGERAKAN KAIL (Tetap sama)
        // -----------------------------------------
        if (currentState == HookState.Turun)
        {
            transform.Translate(Vector3.down * speed * Time.deltaTime);

            if (transform.position.y <= batasBawahY)
            {
                currentState = HookState.Naik;
            }
        }
        else if (currentState == HookState.Naik)
        {
            transform.Translate(Vector3.up * speed * Time.deltaTime);

            if (transform.position.y >= batasAtasY)
            {
                if (ikanYangDitangkap != null)
                {
                    TambahGold(goldPerIkan);
                    Destroy(ikanYangDitangkap); 
                    ikanYangDitangkap = null;   
                }
                
                currentState = HookState.Turun;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (currentState == HookState.Turun && other.CompareTag("Fish"))
        {
            ikanYangDitangkap = other.gameObject;
            ikanYangDitangkap.transform.SetParent(this.transform);
            
            if (ikanYangDitangkap.GetComponent<Fish>() != null)
            {
                ikanYangDitangkap.GetComponent<Fish>().enabled = false;
            }

            currentState = HookState.Naik;
        }
    }

    void TambahGold(int jumlah)
    {
        totalGold += jumlah;
        Debug.Log("Dapat ikan! Total Gold sekarang: " + totalGold);
    }
}