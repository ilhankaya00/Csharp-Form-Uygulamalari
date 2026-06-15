#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;

public interface IDamageable
{
    void TakeDamage(float damage);
    void Heal(float amount);
}

public interface IFireSystem 
{
    float GetCurrentHealth();
    float GetCurrentAmmo();
}

[RequireComponent(typeof(NavMeshAgent))] // Ensure NavMeshAgent component exists
public class AIController : MonoBehaviour
{
    [Header("AI Temel Ayarları")]
    [SerializeField] private bool isDostAI = false; // Düşman AI olarak ayarlandı
    [SerializeField] private float saglik = 100f;
    [SerializeField] private float maksimumSaglik = 100f;
    [SerializeField] private float hareketHizi = 5f;
    [SerializeField] private float kosmaHizi = 10f;
    [SerializeField] private float gizliHiz = 2f;
    [SerializeField] private bool gizliModKullan = false;
    
    [Header("Saldırı Ayarları")]
    [SerializeField] private float saldiriMenzili = 2f;
    [SerializeField] private float uzakSaldiriMenzili = 15f;
    [SerializeField] private float saldiriHasari = 10f;
    [SerializeField] private float kritikHasarCarpani = 2f;
    [SerializeField] private float saldiriYenilenme = 2f;
    [SerializeField] private LayerMask hedefKatmanlari;
    [SerializeField] private bool ozelSaldiriKullanabilir = true;
    [SerializeField] private float ozelSaldiriYenilenme = 10f;
    
    [Header("Görüş ve Algılama Ayarları")]
    [SerializeField] private float gorusYaricapi = 20f;
    [SerializeField] private float gorusAcisi = 120f;
    [SerializeField] private float duymaYaricapi = 10f;
    [SerializeField] private LayerMask engelKatmani;
    [SerializeField] private bool duvarlarinArkasiniBilir = false;
    [SerializeField] private float hafizaSuresi = 5f;
    
    [Header("Yardım ve Destek Ayarları")]
    [SerializeField] private float yardimSaglikEsigi = 30f;
    [SerializeField] private float yardimCephaneEsigi = 10f;
    [SerializeField] private GameObject saglikKiti;
    [SerializeField] private GameObject cephaneKiti;
    [SerializeField] private float iyilestirmeMiktari = 25f;
    [SerializeField] private float iyilestirmeYenilenme = 15f;
    [SerializeField] private bool dostlariCanlandirabilir = true;
    
    [Header("Taktiksel Davranış")]
    [SerializeField] private bool siperKullan = true;
    [SerializeField] private LayerMask siperKatmani;
    [SerializeField] private float siperAramaYaricapi = 10f;
    [SerializeField] private float cevirmeUzakligi = 5f;
    [SerializeField] private bool formasyonKullan = true;
    [SerializeField] private float formasyonAraligi = 2f;
    
    [Header("Animasyonlar")]
    [SerializeField] private Animator aiAnimator;
    [SerializeField] private string bekleAnimAdi = "Idle";
    [SerializeField] private string yurumeAnimAdi = "Walk";
    [SerializeField] private string kosmaAnimAdi = "Run";
    [SerializeField] private string gizliAnimAdi = "Stealth";
    [SerializeField] private string yakinSaldiriAnimAdi = "MeleeAttack";
    [SerializeField] private string uzakSaldiriAnimAdi = "RangedAttack";
    [SerializeField] private string ozelSaldiriAnimAdi = "SpecialAttack";
    [SerializeField] private string yardimAnimAdi = "Help";
    [SerializeField] private string hasarAlmaAnimAdi = "HitReact";
    [SerializeField] private string olumAnimAdi = "Death";
    
    [Header("Efektler")]
    [SerializeField] private ParticleSystem saldiriEfekti;
    [SerializeField] private ParticleSystem iyilestirmeEfekti;
    [SerializeField] private ParticleSystem ozelSaldiriEfekti;
    [SerializeField] private AudioClip saldiriSesi;
    [SerializeField] private AudioClip hasarSesi;
    [SerializeField] private AudioClip olumSesi;
    
    private NavMeshAgent ajan;
    private Transform oyuncu;
    private Transform mevcutHedef;
    private IFireSystem oyuncuAtesKontrol;
    private AudioSource sesCihazi;
    private bool saldiriyor;
    private bool yardimEdiyor;
    private bool ozelSaldiriKullaniyor;
    private Vector3 sonBilinenOyuncuKonum;
    private AIState mevcutDurum;
    private List<Transform> menzildekiDostlar = new List<Transform>();
    private Dictionary<Transform, float> hedefHafiza = new Dictionary<Transform, float>();
    private Vector3 mevcutSiperKonumu;
    private Vector3[] devriyeNoktalari;
    private int mevcutDevriyeIndeksi = 0;
    private float sonSaldiriZamani;
    private float sonIyilestirmeZamani;
    private bool navMeshHazir = false;
    
    private enum AIState
    {
        Bekle,
        Devriye,
        Takip,
        Saldiri,
        Yardim,
        Geriçekilme,
        SiperAlma,
        Cevirme,
        OzelSaldiri,
        Formasyon
    }
    
    private void Start()
    {
        BilesenleriBaşlat();
        StartCoroutine(NavMeshKontrol());
    }
    
    private void BilesenleriBaşlat()
    {
        // Get required components
        ajan = GetComponent<NavMeshAgent>();
        if (ajan == null)
        {
            Debug.LogError("NavMeshAgent component is missing! Adding one...");
            ajan = gameObject.AddComponent<NavMeshAgent>();
        }

        sesCihazi = GetComponent<AudioSource>();
        if (sesCihazi == null)
        {
            sesCihazi = gameObject.AddComponent<AudioSource>();
        }

        // Find and setup player references
        oyuncu = GameObject.FindGameObjectWithTag("Player")?.transform;
        if(oyuncu != null)
        {
            oyuncuAtesKontrol = oyuncu.GetComponent<IFireSystem>();
            mevcutHedef = oyuncu;
        }
        else
        {
            Debug.LogWarning("Player not found in scene!");
        }
        
        // Initialize agent settings
        if (ajan != null)
        {
            ajan.speed = hareketHizi;
        }
        
        mevcutDurum = AIState.Takip;
        sonSaldiriZamani = -saldiriYenilenme;
        sonIyilestirmeZamani = -iyilestirmeYenilenme;
    }

    private IEnumerator NavMeshKontrol()
    {
        while (!NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 1.0f, NavMesh.AllAreas))
        {
            Debug.LogWarning("Waiting for NavMesh to be ready...");
            yield return new WaitForSeconds(0.5f);
        }

        navMeshHazir = true;
        DevriyeNoktalariniOlustur();
        KorutinleriBaslat();
    }
    
    private void DevriyeNoktalariniOlustur()
    {
        devriyeNoktalari = new Vector3[4];
        float yaricap = 10f;
        
        for(int i = 0; i < devriyeNoktalari.Length; i++)
        {
            float aci = i * (360f / devriyeNoktalari.Length);
            Vector3 yon = Quaternion.Euler(0, aci, 0) * Vector3.forward;
            Vector3 potansiyelKonum = transform.position + yon * yaricap;

            if (NavMesh.SamplePosition(potansiyelKonum, out NavMeshHit hit, yaricap, NavMesh.AllAreas))
            {
                devriyeNoktalari[i] = hit.position;
            }
            else
            {
                devriyeNoktalari[i] = transform.position;
            }
        }
    }
    
    private void KorutinleriBaslat()
    {
        if (!navMeshHazir) return;

        StartCoroutine(AIDavranisGuncelle());
        StartCoroutine(HedefHafizaGuncelle());
        StartCoroutine(HedefleriTara());
        
        if(isDostAI && oyuncu != null)
        {
            StartCoroutine(OyuncuDurumunuKontrolEt());
            StartCoroutine(DostlariTara());
        }
        
        if(siperKullan)
        {
            StartCoroutine(SiperKonumunuGuncelle());
        }
    }
    
    private IEnumerator HedefleriTara()
    {
        while(true)
        {
            if (!navMeshHazir) yield return new WaitForSeconds(0.2f);

            Collider[] menzildekiHedefler = Physics.OverlapSphere(transform.position, gorusYaricapi, hedefKatmanlari);
            
            foreach(Collider hedef in menzildekiHedefler)
            {
                if(hedef != null)
                {
                    Vector3 hedefeYon = (hedef.transform.position - transform.position).normalized;
                    
                    if(Vector3.Angle(transform.forward, hedefeYon) < gorusAcisi / 2)
                    {
                        float hedefeUzaklik = Vector3.Distance(transform.position, hedef.transform.position);
                        
                        if(!Physics.Raycast(transform.position, hedefeYon, hedefeUzaklik, engelKatmani) || duvarlarinArkasiniBilir)
                        {
                            mevcutHedef = hedef.transform;
                            hedefHafiza[mevcutHedef] = hafizaSuresi;
                        }
                    }
                }
            }
            
            yield return new WaitForSeconds(0.2f);
        }
    }
    
    private IEnumerator OyuncuDurumunuKontrolEt()
    {
        while(true)
        {
            if (!navMeshHazir) yield return new WaitForSeconds(1f);

            if(oyuncu != null && oyuncuAtesKontrol != null)
            {
                float oyuncuSaglik = oyuncuAtesKontrol.GetCurrentHealth();
                float oyuncuCephane = oyuncuAtesKontrol.GetCurrentAmmo();
                
                if(oyuncuSaglik < yardimSaglikEsigi || oyuncuCephane < yardimCephaneEsigi)
                {
                    yardimEdiyor = true;
                    mevcutHedef = oyuncu;
                }
            }
            
            yield return new WaitForSeconds(1f);
        }
    }
    
    private IEnumerator DostlariTara()
    {
        while(true)
        {
            if (!navMeshHazir) yield return new WaitForSeconds(1f);

            menzildekiDostlar.Clear();
            Collider[] yakindakiDostlar = Physics.OverlapSphere(transform.position, gorusYaricapi);
            
            foreach(Collider dost in yakindakiDostlar)
            {
                if(dost != null)
                {
                    AIController dostAI = dost.GetComponent<AIController>();
                    if(dostAI != null && dostAI.isDostAI && dost.transform != transform)
                    {
                        menzildekiDostlar.Add(dost.transform);
                    }
                }
            }
            
            yield return new WaitForSeconds(1f);
        }
    }
    
    private void HandleIdleState()
    {
        if(aiAnimator != null)
        {
            aiAnimator.Play(bekleAnimAdi);
        }
        if(ajan != null && navMeshHazir)
        {
            ajan.isStopped = true;
        }
    }
    
    private void HandlePatrolState()
    {
        if(ajan != null && navMeshHazir)
        {
            ajan.isStopped = false;
            ajan.speed = gizliHiz;
            
            if(Vector3.Distance(transform.position, devriyeNoktalari[mevcutDevriyeIndeksi]) < 1f)
            {
                mevcutDevriyeIndeksi = (mevcutDevriyeIndeksi + 1) % devriyeNoktalari.Length;
            }
            
            if (NavMesh.SamplePosition(devriyeNoktalari[mevcutDevriyeIndeksi], out NavMeshHit hit, 1.0f, NavMesh.AllAreas))
            {
                ajan.SetDestination(devriyeNoktalari[mevcutDevriyeIndeksi]);
            }
        }
        
        if(aiAnimator != null)
        {
            aiAnimator.Play(yurumeAnimAdi);
        }
    }
    
    private void HandleChaseState()
    {
        if(mevcutHedef != null && ajan != null && navMeshHazir)
        {
            ajan.isStopped = false;
            ajan.speed = kosmaHizi;

            if (NavMesh.SamplePosition(mevcutHedef.position, out NavMeshHit hit, 1.0f, NavMesh.AllAreas))
            {
                ajan.SetDestination(mevcutHedef.position);
            }
            
            if(aiAnimator != null)
            {
                aiAnimator.Play(kosmaAnimAdi);
            }
            
            // Hedef menzildeyse saldırı durumuna geç
            float hedefeUzaklik = Vector3.Distance(transform.position, mevcutHedef.position);
            if(hedefeUzaklik <= saldiriMenzili)
            {
                mevcutDurum = AIState.Saldiri;
            }
        }
    }
    
    private void HandleAttackState()
    {
        if(mevcutHedef != null && Time.time > sonSaldiriZamani + saldiriYenilenme)
        {
            if(ajan != null && navMeshHazir)
            {
                ajan.isStopped = true;
            }
            transform.LookAt(mevcutHedef);
            
            if(aiAnimator != null)
            {
                aiAnimator.Play(yakinSaldiriAnimAdi);
            }
            
            if(saldiriEfekti != null)
            {
                saldiriEfekti.Play();
            }
            
            if(saldiriSesi != null && sesCihazi != null)
            {
                sesCihazi.PlayOneShot(saldiriSesi);
            }
            
            if(mevcutHedef.TryGetComponent<IDamageable>(out IDamageable hasar))
            {
                float sonHasar = saldiriHasari;
                if(Random.value < 0.2f)
                {
                    sonHasar *= kritikHasarCarpani;
                }
                
                hasar.TakeDamage(sonHasar);
            }
            
            sonSaldiriZamani = Time.time;
        }
    }
    
    private void HandleHelpState()
    {
        if(mevcutHedef != null && Time.time > sonIyilestirmeZamani + iyilestirmeYenilenme)
        {
            if(ajan != null && navMeshHazir)
            {
                if (NavMesh.SamplePosition(mevcutHedef.position, out NavMeshHit hit, 1.0f, NavMesh.AllAreas))
                {
                    ajan.SetDestination(mevcutHedef.position);
                }
            }
            
            if(Vector3.Distance(transform.position, mevcutHedef.position) < saldiriMenzili)
            {
                if(aiAnimator != null)
                {
                    aiAnimator.Play(yardimAnimAdi);
                }
                
                if(mevcutHedef.TryGetComponent<IDamageable>(out IDamageable iyilestir))
                {
                    iyilestir.Heal(iyilestirmeMiktari);
                }
                
                if(iyilestirmeEfekti != null)
                {
                    iyilestirmeEfekti.Play();
                }
                
                sonIyilestirmeZamani = Time.time;
                yardimEdiyor = false;
            }
        }
    }
    
    private void HandleRetreatState()
    {
        if(mevcutHedef != null && ajan != null)
        {
            Vector3 geriCekilmeYonu = transform.position - mevcutHedef.position;
            Vector3 geriCekilmeKonumu = transform.position + geriCekilmeYonu.normalized * 10f;
            
            ajan.SetDestination(geriCekilmeKonumu);
            
            if(aiAnimator != null)
            {
                aiAnimator.Play(kosmaAnimAdi);
            }
        }
    }
    
    private void HandleSpecialAttackState()
    {
        if(mevcutHedef != null)
        {
            if(ajan != null)
            {
                ajan.isStopped = true;
            }
            transform.LookAt(mevcutHedef);
            StartCoroutine(OzelSaldiriYap());
        }
    }
    
    private bool HedefiGorebiliyor()
    {
        if(mevcutHedef == null) return false;
        
        Vector3 hedefeYon = (mevcutHedef.position - transform.position).normalized;
        float hedefeUzaklik = Vector3.Distance(transform.position, mevcutHedef.position);
        
        if(hedefeUzaklik <= gorusYaricapi && 
           Vector3.Angle(transform.forward, hedefeYon) < gorusAcisi / 2)
        {
            if(!Physics.Raycast(transform.position, hedefeYon, hedefeUzaklik, engelKatmani) || duvarlarinArkasiniBilir)
            {
                return true;
            }
        }
        
        return false;
    }
    
    private IEnumerator AIDavranisGuncelle()
    {
        while(true)
        {
            DurumGuncelle();
            MevcutDurumuYonet();
            yield return new WaitForSeconds(0.1f);
        }
    }
    
    private void DurumGuncelle()
    {
        if(saglik < maksimumSaglik * 0.3f && siperKullan)
        {
            mevcutDurum = AIState.SiperAlma;
            return;
        }
        
        if(yardimEdiyor)
        {
            mevcutDurum = AIState.Yardim;
            return;
        }
        
        if(OzelSaldiriKullanabilir() && mevcutHedef != null)
        {
            mevcutDurum = AIState.OzelSaldiri;
            return;
        }
        
        if(HedefiGorebiliyor())
        {
            float hedefeUzaklik = Vector3.Distance(transform.position, mevcutHedef.position);
            
            if(hedefeUzaklik <= saldiriMenzili)
            {
                mevcutDurum = AIState.Saldiri;
            }
            else
            {
                mevcutDurum = AIState.Takip;
            }
        }
        else if(mevcutHedef != null) // Hedef varsa ama görünmüyorsa takip et
        {
            mevcutDurum = AIState.Takip;
        }
        else
        {
            mevcutDurum = gizliModKullan ? AIState.Devriye : AIState.Bekle;
        }
    }
    
    private void MevcutDurumuYonet()
    {
        switch(mevcutDurum)
        {
            case AIState.Bekle:
                HandleIdleState();
                break;
            case AIState.Devriye:
                HandlePatrolState();
                break;
            case AIState.Takip:
                HandleChaseState();
                break;
            case AIState.Saldiri:
                HandleAttackState();
                break;
            case AIState.Yardim:
                HandleHelpState();
                break;
            case AIState.Geriçekilme:
                HandleRetreatState();
                break;
            case AIState.SiperAlma:
                HandleCoverState();
                break;
            case AIState.Cevirme:
                HandleFlankingState();
                break;
            case AIState.OzelSaldiri:
                HandleSpecialAttackState();
                break;
            case AIState.Formasyon:
                HandleFormationState();
                break;
        }
    }
    
    private bool OzelSaldiriKullanabilir()
    {
        return ozelSaldiriKullanabilir && !ozelSaldiriKullaniyor && 
               saglik > maksimumSaglik * 0.5f && Random.value < 0.1f;
    }
    
    private IEnumerator OzelSaldiriYap()
    {
        ozelSaldiriKullaniyor = true;
        
        if(aiAnimator != null)
        {
            aiAnimator.Play(ozelSaldiriAnimAdi);
        }
        
        if(ozelSaldiriEfekti != null)
        {
            ozelSaldiriEfekti.Play();
        }
        
        float ozelHasar = saldiriHasari * 2f;
        if(mevcutHedef != null && mevcutHedef.TryGetComponent<IDamageable>(out IDamageable hasar))
        {
            hasar.TakeDamage(ozelHasar);
        }
        
        yield return new WaitForSeconds(ozelSaldiriYenilenme);
        ozelSaldiriKullaniyor = false;
    }
    
    private void HandleCoverState()
    {
        if(mevcutSiperKonumu != Vector3.zero && ajan != null)
        {
            ajan.SetDestination(mevcutSiperKonumu);
            
            if(aiAnimator != null)
            {
                aiAnimator.Play(gizliAnimAdi);
            }
            
            if(Vector3.Distance(transform.position, mevcutSiperKonumu) < 0.5f)
            {
                StartCoroutine(SaglikYenile());
            }
        }
    }
    
    private IEnumerator SaglikYenile()
    {
        while(saglik < maksimumSaglik && mevcutDurum == AIState.SiperAlma)
        {
            saglik += iyilestirmeMiktari * Time.deltaTime;
            saglik = Mathf.Min(saglik, maksimumSaglik);
            
            if(iyilestirmeEfekti != null)
            {
                iyilestirmeEfekti.Play();
            }
            
            yield return null;
        }
    }
    
    private IEnumerator SiperKonumunuGuncelle()
    {
        while(true)
        {
            if(mevcutHedef != null)
            {
                Collider[] siperler = Physics.OverlapSphere(transform.position, siperAramaYaricapi, siperKatmani);
                float enIyiSiperPuani = float.MinValue;
                
                foreach(Collider siper in siperler)
                {
                    if(siper != null)
                    {
                        Vector3 hedefeYon = (mevcutHedef.position - siper.transform.position).normalized;
                        float siperPuani = Vector3.Dot(hedefeYon, transform.forward);
                        
                        if(siperPuani > enIyiSiperPuani)
                        {
                            enIyiSiperPuani = siperPuani;
                            mevcutSiperKonumu = siper.transform.position;
                        }
                    }
                }
            }
            
            yield return new WaitForSeconds(1f);
        }
    }
    
    private void HandleFlankingState()
    {
        if(mevcutHedef != null && ajan != null)
        {
            Vector3 hedefeYon = (mevcutHedef.position - transform.position).normalized;
            Vector3 cevirmeKonumu = mevcutHedef.position + Vector3.Cross(hedefeYon, Vector3.up) * cevirmeUzakligi;
            
            ajan.SetDestination(cevirmeKonumu);
            
            if(aiAnimator != null)
            {
                aiAnimator.Play(kosmaAnimAdi);
            }
        }
    }
    
    private void HandleFormationState()
    {
        if(formasyonKullan && menzildekiDostlar.Count > 0 && ajan != null)
        {
            Vector3 formasyonMerkezi = Vector3.zero;
            foreach(Transform dost in menzildekiDostlar)
            {
                if(dost != null)
                {
                    formasyonMerkezi += dost.position;
                }
            }
            formasyonMerkezi /= menzildekiDostlar.Count;
            
            Vector3 formasyonKonumu = formasyonMerkezi + (transform.position - formasyonMerkezi).normalized * formasyonAraligi;
            ajan.SetDestination(formasyonKonumu);
        }
    }
    
    private IEnumerator HedefHafizaGuncelle()
    {
        while(true)
        {
            List<Transform> unutulanHedefler = new List<Transform>();
            
            foreach(var hedef in hedefHafiza)
            {
                if(hedef.Key != null)
                {
                    hedefHafiza[hedef.Key] -= Time.deltaTime;
                    
                    if(hedefHafiza[hedef.Key] <= 0)
                    {
                        unutulanHedefler.Add(hedef.Key);
                    }
                }
                else
                {
                    unutulanHedefler.Add(hedef.Key);
                }
            }
            
            foreach(var hedef in unutulanHedefler)
            {
                hedefHafiza.Remove(hedef);
            }
            
            yield return new WaitForSeconds(0.5f);
        }
    }
    
    public void OnDamageTaken(float hasar, Vector3 vurulmaNoktasi)
    {
        saglik -= hasar;
        
        if(aiAnimator != null)
        {
            aiAnimator.Play(hasarAlmaAnimAdi);
        }
        
        if(hasarSesi != null && sesCihazi != null)
        {
            sesCihazi.PlayOneShot(hasarSesi);
        }
        
        if(saglik <= 0)
        {
            Ol();
        }
    }
    
    private void Ol()
    {
        if(aiAnimator != null)
        {
            aiAnimator.Play(olumAnimAdi);
        }
        
        if(olumSesi != null && sesCihazi != null)
        {
            sesCihazi.PlayOneShot(olumSesi);
        }
        
        StartCoroutine(OlumSirasi());
    }
    
    private IEnumerator OlumSirasi()
    {
        float olumAnimUzunlugu = 0f;
        if(aiAnimator != null)
        {
            olumAnimUzunlugu = aiAnimator.GetCurrentAnimatorStateInfo(0).length;
        }
        
        yield return new WaitForSeconds(olumAnimUzunlugu);
        
        if(ozelSaldiriEfekti != null)
        {
            ozelSaldiriEfekti.Play();
        }
        
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
