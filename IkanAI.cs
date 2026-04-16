using UnityEngine;

public class IkanAI : MonoBehaviour
{
    [Header("Gerakan Ikan")]
    public float speed = 2f;

    [Header("Area Air (Batas Y)")]
    public float batasBawah = -4f;
    public float batasAtas = -2f;

    [Header("Deteksi Kail")]
    public float jarakDeteksi = 2f;
    public float jarakMakan = 0.3f;

    private Transform hook;
    private FishingManager fishingManager;

    private Vector3 arahGerak;
    private float timerGantiArah;

    void Start()
    {
        // 🔥 Ambil FishingManager otomatis
        FishingManager fm = FindObjectOfType<FishingManager>();

        if (fm != null)
        {
            hook = fm.hook;
            fishingManager = fm;
        }

        GantiArah();
    }

    void Update()
    {
        if (hook == null) return;

        // 🐟 GERAK KIRI - KANAN SAJA
        transform.Translate(arahGerak * speed * Time.deltaTime);

        // 🔁 Ganti arah tiap beberapa detik
        timerGantiArah -= Time.deltaTime;
        if (timerGantiArah <= 0)
        {
            GantiArah();
        }

        // 🔒 BATASI AGAR TETAP DI AIR (GAK KE LANGIT)
        float yClamp = Mathf.Clamp(transform.position.y, batasBawah, batasAtas);
        transform.position = new Vector3(transform.position.x, yClamp, transform.position.z);

        // 🎣 DETEKSI KAIL
        float jarak = Vector3.Distance(transform.position, hook.position);

        if (jarak < jarakDeteksi)
        {
            // 👀 sedikit tertarik (pelan banget)
            transform.position = Vector3.Lerp(
                transform.position,
                new Vector3(hook.position.x, transform.position.y, transform.position.z), // hanya X!
                0.5f * Time.deltaTime
            );

            // 🍽️ makan kalau sangat dekat
            if (jarak < jarakMakan)
            {
                if (fishingManager != null)
                {
                    fishingManager.IkanMakanUmpan(gameObject);
                }
            }
        }
    }

    void GantiArah()
    {
        // ❌ NO Y MOVEMENT (biar gak naik)
        arahGerak = new Vector3(Random.Range(-1f, 1f), 0f, 0f).normalized;

        timerGantiArah = Random.Range(2f, 5f);
    }
}