using UnityEngine;

public class FishingManager : MonoBehaviour
{
    public enum FishingState { Idle, Charging, Casting, Waiting, Biting, Reeling }
    public FishingState currentState = FishingState.Idle;

    [Header("Referensi Objek")]
    public Transform rodTip; 
    public Transform hook; 
    public LineRenderer taliPancing; 
    public BoatController boat; 

    [Header("Pengaturan Gerak")]
    public float chargeSpeed = 5f;
    public float maxKedalaman = 8f;
    public float kecepatanTurun = 4f;
    public float kecepatanTarik = 5f;

    [Header("Skor & Gold")]
    public int totalGold = 0;
    public int goldPerIkan = 10;

    private float currentPower = 0f;
    private float targetKedalamanY;
    private float posisiAwalHookY;
    private GameObject ikanSaatIni;

    void Start()
    {
        // 🔥 AUTO CARI BOAT (biar gak ribet)
        if (boat == null)
        {
            boat = FindObjectOfType<BoatController>();
            if (boat == null)
                Debug.LogError("BoatController tidak ditemukan di scene!");
        }

        // 🔥 VALIDASI
        if (hook == null) Debug.LogError("HOOK BELUM DIISI!");
        if (rodTip == null) Debug.LogError("RODTIP BELUM DIISI!");
        if (taliPancing == null) Debug.LogWarning("LineRenderer belum diisi!");

        if (hook != null)
            posisiAwalHookY = hook.position.y;

        if (taliPancing != null)
            taliPancing.positionCount = 2;
    }

    void Update()
    {
        UpdateVisualSenar();
        LogikaStatePancingan();
    }

    void UpdateVisualSenar()
    {
        if (rodTip != null && hook != null && taliPancing != null)
        {
            taliPancing.SetPosition(0, rodTip.position);
            taliPancing.SetPosition(1, hook.position);
        }
    }

    void LogikaStatePancingan()
    {
        // 🔥 STOP kalau object penting belum ada
        if (hook == null || rodTip == null) return;

        switch (currentState)
        {
            case FishingState.Idle:

                if (boat != null)
                    boat.isFishing = false;

                hook.position = new Vector3(rodTip.position.x, posisiAwalHookY, hook.position.z);

                if (Input.GetKeyDown(KeyCode.Space))
                {
                    currentState = FishingState.Charging;
                    currentPower = 0f;

                    if (boat != null)
                        boat.isFishing = true;
                }
                break;

            case FishingState.Charging:
                currentPower += chargeSpeed * Time.deltaTime;
                currentPower = Mathf.Clamp01(currentPower);

                if (Input.GetKeyUp(KeyCode.Space))
                {
                    targetKedalamanY = posisiAwalHookY - (maxKedalaman * currentPower);
                    currentState = FishingState.Casting;
                }
                break;

            case FishingState.Casting:
                hook.Translate(Vector3.down * kecepatanTurun * Time.deltaTime);

                if (hook.position.y <= targetKedalamanY)
                    currentState = FishingState.Waiting;
                break;

            case FishingState.Waiting:
                if (Input.GetKeyDown(KeyCode.G) || Input.GetKeyDown(KeyCode.Return))
                    currentState = FishingState.Reeling;
                break;

            case FishingState.Biting:
                if (Input.GetKeyDown(KeyCode.G) || Input.GetKeyDown(KeyCode.Return))
                {
                    Debug.Log("STRIKE BERHASIL!");
                    currentState = FishingState.Reeling;
                }
                break;

            case FishingState.Reeling:
                hook.Translate(Vector3.up * kecepatanTarik * Time.deltaTime);

                if (hook.position.y >= posisiAwalHookY)
                {
                    if (ikanSaatIni != null)
                    {
                        TambahGold(goldPerIkan);
                        Destroy(ikanSaatIni);
                        ikanSaatIni = null;
                    }

                    currentState = FishingState.Idle;
                }
                break;
        }
    }

    public void IkanMakanUmpan(GameObject ikan)
    {
        if (hook == null) return;

        if (currentState == FishingState.Waiting || currentState == FishingState.Casting)
        {
            ikanSaatIni = ikan;

            if (ikanSaatIni != null)
            {
                ikanSaatIni.transform.SetParent(hook);
                ikanSaatIni.transform.localPosition = Vector3.zero;
            }

            currentState = FishingState.Biting;
            Debug.Log("STRIKE! Tekan G atau Enter!");
        }
    }

    void TambahGold(int jumlah)
    {
        totalGold += jumlah;
        Debug.Log("Ikan Berhasil Dipancing! Gold: " + totalGold);
    }
}