using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // TextMeshPro için gerekli

public class Firesystem : MonoBehaviour
{
    [Header("Silah Ayarları")]
    [SerializeField] private GameObject rayPoint;
    [SerializeField] private float range = 100f;
    [SerializeField] private float gunCooldown = 0.2f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private bool useBackupRayPoint = true;

    [Header("Mermi Ayarları")]
    [SerializeField] private int maxAmmo = 30; // Şarjör kapasitesi
    [SerializeField] private int totalAmmo = 90; // Toplam mermi
    [SerializeField] private float reloadTime = 2f; // Şarjör değiştirme süresi
    [SerializeField] private bool infiniteAmmo = false; // Sonsuz mermi modu
    [SerializeField] private TextMeshProUGUI ammoText; // Mermi sayısını gösterecek text
    private int currentAmmo; // Şarjördeki mevcut mermi
    private bool isReloading = false;

    [Header("Efektler")]
    [SerializeField] private ParticleSystem muzzleFlash; // Tek namlu efekti
    [SerializeField] private Light muzzleLight; // Namlu ışığı
    [SerializeField] private float muzzleLightDuration = 0.05f; // Namlu ışığının görünme süresi
    [SerializeField] private float muzzleLightIntensity = 2f; // Namlu ışığının yoğunluğu
    [SerializeField] private GameObject hitEffect;
    [SerializeField] private Transform shellEjectionPoint; // Boş kovan çıkış noktası
    [SerializeField] private GameObject shellPrefab; // Boş kovan prefabı
    [SerializeField] private float shellEjectionForce = 2f; // Kovan fırlatma gücü
    
    [Header("Ses Ayarları")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip fireSound;
    [SerializeField] private AudioClip emptyClickSound; // Mermi bittiğinde çıkacak ses
    [SerializeField] private AudioClip reloadSound; // Şarjör değiştirme sesi
    [SerializeField] private float maxVolume = 1f;
    
    private float nextFireTime;
    private bool canFire = true;
    private bool isSystemInitialized = false;
    private Camera mainCamera;
    private Coroutine muzzleLightCoroutine;

    private void Awake()
    {
        try
        {
            InitializeComponents();
            currentAmmo = maxAmmo; // Başlangıçta şarjörü doldur
            UpdateAmmoText(); // Mermi text'ini güncelle
            
            // Başlangıçta muzzle ışığını kapat
            if (muzzleLight != null)
            {
                muzzleLight.enabled = false;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Başlatma sırasında hata: {e.Message}");
            enabled = false;
        }
    }

    private void Update()
    {
        if (!isSystemInitialized) return;

        try
        {
            HandleReloadInput();
            HandleFireInput();
            UpdateAmmoText(); // Her frame'de mermi text'ini güncelle
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Update sırasında hata: {e.Message}");
        }
    }

    private void UpdateAmmoText()
    {
        if (ammoText != null)
        {
            if (infiniteAmmo)
            {
                ammoText.text = $"{currentAmmo} / ∞";
            }
            else
            {
                ammoText.text = $"{currentAmmo} / {totalAmmo}";
            }

            // Mermi azaldığında renk değişimi
            if (currentAmmo <= maxAmmo * 0.3f) // %30'un altında
            {
                ammoText.color = Color.red;
            }
            else if (currentAmmo <= maxAmmo * 0.6f) // %60'ın altında
            {
                ammoText.color = Color.yellow;
            }
            else
            {
                ammoText.color = Color.white;
            }
        }
    }

    private void HandleReloadInput()
    {
        if (Input.GetKeyDown(KeyCode.R) && !isReloading && currentAmmo < maxAmmo && totalAmmo > 0)
        {
            StartCoroutine(ReloadCoroutine());
        }
    }

    private void HandleFireInput()
    {
        if (Input.GetKey(KeyCode.Mouse0) && canFire && !isReloading && Time.time >= nextFireTime)
        {
            if (currentAmmo > 0 || infiniteAmmo)
            {
                Fire();
                nextFireTime = Time.time + gunCooldown;
                if (!infiniteAmmo)
                {
                    currentAmmo--;
                }
            }
            else
            {
                PlayEmptyClickSound();
            }
        }
    }

    private IEnumerator ReloadCoroutine()
    {
        isReloading = true;
        
        // Reload sesi çal
        if (reloadSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(reloadSound);
        }

        yield return new WaitForSeconds(reloadTime);

        if (!infiniteAmmo)
        {
            int ammoNeeded = maxAmmo - currentAmmo;
            int ammoToAdd = Mathf.Min(ammoNeeded, totalAmmo);
            currentAmmo += ammoToAdd;
            totalAmmo -= ammoToAdd;
        }
        else
        {
            currentAmmo = maxAmmo;
        }

        isReloading = false;
    }

    private void Fire()
    {
        if (!isSystemInitialized || rayPoint == null) return;

        try
        {
            PlayMuzzleEffect();
            EjectShell();
            
            RaycastHit hit;
            Vector3 rayOrigin = rayPoint.transform.position;
            Vector3 rayDirection = rayPoint.transform.forward;

            if (Physics.Raycast(rayOrigin, rayDirection, out hit, range))
            {
                HandleHit(hit);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Fire fonksiyonunda hata: {e.Message}");
            FallbackFire();
        }
    }

    private void PlayMuzzleEffect()
    {
        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }

        // Muzzle ışığı efekti
        if (muzzleLight != null)
        {
            // Eğer önceki ışık coroutine'i çalışıyorsa durdur
            if (muzzleLightCoroutine != null)
            {
                StopCoroutine(muzzleLightCoroutine);
            }
            muzzleLightCoroutine = StartCoroutine(MuzzleLightEffect());
        }
    }

    private IEnumerator MuzzleLightEffect()
    {
        muzzleLight.enabled = true;
        muzzleLight.intensity = muzzleLightIntensity;
        
        yield return new WaitForSeconds(muzzleLightDuration);
        
        muzzleLight.enabled = false;
    }

    private void EjectShell()
    {
        if (shellEjectionPoint != null && shellPrefab != null)
        {
            GameObject shell = Instantiate(shellPrefab, shellEjectionPoint.position, shellEjectionPoint.rotation);
            Rigidbody shellRb = shell.GetComponent<Rigidbody>();
            
            if (shellRb != null)
            {
                // Rastgele yöne doğru kovan fırlatma
                Vector3 randomDirection = shellEjectionPoint.right + shellEjectionPoint.up * Random.Range(0.5f, 1f);
                shellRb.AddForce(randomDirection * shellEjectionForce, ForceMode.Impulse);
                shellRb.AddTorque(Random.insideUnitSphere * shellEjectionForce, ForceMode.Impulse);
                
                Destroy(shell, 5f); // 5 saniye sonra kovanı yok et
            }
        }
    }

    private void PlayEmptyClickSound()
    {
        if (emptyClickSound != null && audioSource != null && Time.time >= nextFireTime)
        {
            audioSource.PlayOneShot(emptyClickSound);
            nextFireTime = Time.time + gunCooldown;
        }
    }

    // Mevcut mermi ve toplam mermi bilgisini almak için public metodlar
    public int GetCurrentAmmo() => currentAmmo;
    public int GetTotalAmmo() => totalAmmo;
    public bool IsReloading() => isReloading;

    // Mermi ekleme metodu (örneğin mermi kutusu aldığında)
    public void AddAmmo(int amount)
    {
        if (!infiniteAmmo)
        {
            totalAmmo += amount;
            UpdateAmmoText(); // Mermi eklendiğinde text'i güncelle
        }
    }

   // ... önceki kodlar aynı ...

    private void InitializeComponents()
    {
        // Ana bileşenlerin kontrolü ve yedek çözümler
        if (rayPoint == null && useBackupRayPoint)
        {
            rayPoint = new GameObject("BackupRayPoint");
            rayPoint.transform.SetParent(transform);
            rayPoint.transform.localPosition = Vector3.forward;
            Debug.LogWarning("RayPoint bulunamadı. Yedek RayPoint oluşturuldu.");
        }

        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogWarning("Ana kamera bulunamadı!");
        }

        // Ses sistemi kontrolü
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        // Text kontrolü
        if (ammoText == null)
        {
            Debug.LogWarning("Mermi text'i atanmamış!");
        }

        // Muzzle ışığı kontrolü
        if (muzzleLight == null)
        {
            Debug.LogWarning("Muzzle ışığı atanmamış!");
        }

        isSystemInitialized = true;
    }

    private void HandleHit(RaycastHit hit)
    {
        try
        {
            // Çarpma efekti
            if (hitEffect != null)
            {
                GameObject impact = Instantiate(hitEffect, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(impact, 30f);
            }

            // Ses efekti
            if (fireSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(fireSound, maxVolume);
            }

            // Hasar verme
            IDamageable damageable = hit.transform.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(damage);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"HandleHit sırasında hata: {e.Message}");
        }
    }

    private void SafePlayEffects(RaycastHit hit)
    {
        try
        {
            // Namlu efekti
            PlayMuzzleEffect();

            // Çarpma efekti
            if (hitEffect != null)
            {
                GameObject impact = Instantiate(hitEffect, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(impact, 60f);
            }

            // Ses efekti
            if (fireSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(fireSound, maxVolume);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"Efekt oynatma sırasında hata: {e.Message}");
        }
    }

    private void FallbackFire()
    {
        try
        {
            // Basit yedek ateş sistemi
            PlayMuzzleEffect();

            if (fireSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(fireSound, maxVolume);
            }

            // İleri doğru basit bir raycast
            RaycastHit hit;
            if (Physics.Raycast(transform.position, transform.forward, out hit, range))
            {
                if (hitEffect != null)
                {
                    GameObject impact = Instantiate(hitEffect, hit.point, Quaternion.LookRotation(hit.normal));
                    Destroy(impact, 2f);
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"FallbackFire sırasında hata: {e.Message}");
        }
    }

    // Hasar alabilir objeler için interface
    public interface IDamageable
    {
        void TakeDamage(float damage);
    }
}
