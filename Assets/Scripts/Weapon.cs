using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Other Objects")] public WeaponData weaponData;
    public Animator animator;
    public GameObject sniperScope;
    public GameObject weaponCamera;
    public Camera mainCamera;
    public ParticleSystem muzzleFlash;
    public GameObject crosshair;

    [Header("Aim Options")] 
    public bool isAiming = false;
    public bool isReloading = false;
    public bool useSniperScope;

    [Header("Values")] public float timeSinceFired = 0;
    public float sniperScopeFOV = 15f;
    private float originalFOV;
    public float timeBetweenShots;

    [Header("Sounds")] public AudioClip[] audioClips;

    public void Start()
    {
        isReloading = false;
        originalFOV = mainCamera.fieldOfView;
        timeBetweenShots = 1f / (weaponData.rpm / 60f);
        weaponData.currentAmmo = weaponData.maxAmmo;
    }

    private void OnEnable()
    {
        PlayerInput.fireInput += Fire;
        PlayerInput.reloadInput += Reload;
        PlayerInput.aimInput += Aim;
        isAiming = false;
    }

    private void OnDisable()
    {
        PlayerInput.fireInput -= Fire;
        PlayerInput.reloadInput -= Reload;
        PlayerInput.aimInput -= Aim;
        isAiming = false;
    }

    public void Reload()
    {
        if (!isReloading && !isAiming && weaponData.currentAmmo != weaponData.maxAmmo)
        {
            animator.SetTrigger("Reloading");
            soundFXController.instance.PlaySoundFXClip(audioClips[1], transform, 1);
            isReloading = true;
        }
    }
    public void FinishReload()
    {
        weaponData.currentAmmo = weaponData.maxAmmo;
        Debug.Log("Arma recarregada");

        isReloading = false;
    }

    public void Aim()
    {
        crosshair.SetActive(isAiming);
        Debug.Log("aiming");
        if (!isReloading)
        {
            isAiming = !isAiming;
            animator.SetBool("Aiming", isAiming);
            if (useSniperScope)
            {
                if (isAiming)
                {
                    StartCoroutine(SniperOnScope());
                }
                else
                {
                    SniperOnUnScope();
                }
            }
        }
    }

    void SniperOnUnScope()
    {
        sniperScope.SetActive(false);
        weaponCamera.SetActive(true);
        Camera.main.fieldOfView = originalFOV;
    }

    IEnumerator SniperOnScope()
    {
        yield return new WaitForSeconds(0.3f);
        weaponCamera.SetActive(false);
        sniperScope.SetActive(true);
        Camera.main.fieldOfView = sniperScopeFOV;
    }

    public void Fire()
    {
        if (weaponData.currentAmmo > 0)
        {
            if (!isReloading && timeSinceFired > timeBetweenShots)
            {
                if (Physics.Raycast(weaponCamera.transform.position, weaponCamera.transform.forward,
                        out RaycastHit hitInfo,
                        weaponData.maxDistance))
                {
                    Debug.Log(hitInfo.transform.name);
                    if (hitInfo.collider.CompareTag("Enemy"))
                    {
                        AlienController alien = hitInfo.collider.GetComponent<AlienController>();
                        alien.TakeDamage(weaponData.damage);
                    }
                }

                muzzleFlash.Play();
                weaponData.currentAmmo--;
                timeSinceFired = 0f;
                animator.SetTrigger("Shooting");
                soundFXController.instance.PlaySoundFXClip(audioClips[0], transform, .5f);
            }
        }
        else
        {
            Reload();
        }
    }

    public void Update()
    {
        timeSinceFired += Time.deltaTime;
        Debug.DrawRay(weaponCamera.transform.position, weaponCamera.transform.forward, Color.red);
    }
}