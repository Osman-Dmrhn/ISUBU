using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class PlayerShoot : MonoBehaviour
{
    public Camera PlayerCamera;
    public float range = 100;
    public int damage = 25;

    public Transform muzzleeGun;
    public AudioSource audioSource;
    public AudioClip gunSound;
    public GameObject muzzleFlash;

    public float fireRate=0.5f;
    public float aimRate = 0.2f;
    public bool aimRed=false;
    public Image aimImage;



    public int magazineAmmo = 30;

    public Text magazineAmmoText;

    private GameObject hit;
    void Start()
    {
        magazineAmmoText.text=magazineAmmo.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        if (fireRate>0)
         fireRate-= Time.deltaTime;
        if (aimRed)
        {
            aimRate -= Time.deltaTime;
            if(aimRate<=0)
                aimImage.color= Color.black;
        }

        if (Input.GetButtonDown("Fire1")&&magazineAmmo>0&&fireRate<0)
        {
            fireRate = 0.5f;
            magazineAmmo--;
            magazineAmmoText.text = magazineAmmo.ToString();
            PlayerCamera.GetComponent<CameraShake>().TriggerShake(0.1f, 0.04f);
            var flash=Instantiate(muzzleFlash, muzzleeGun);
            Destroy(flash, 0.2f);
            Shoot();
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            magazineAmmo = 30;
            magazineAmmoText.text = magazineAmmo.ToString();
        }
    }

    void Shoot()
    {
        RaycastHit hit;

        Debug.DrawRay(muzzleeGun.position, PlayerCamera.transform.forward * range, Color.yellow, 0.2f);


        audioSource.clip = gunSound;
        audioSource.Play();

        if(Physics.Raycast(muzzleeGun.position,PlayerCamera.transform.forward,out hit,range))
        {
            Debug.Log(hit.collider.name);
            EnemyAI enemy= hit.collider.gameObject.GetComponent<EnemyAI>();
            if(enemy != null)
            {
                enemy.TakeDamage(damage);
                aimImage.color = Color.red;
                aimRed=true;
                aimRate = 0.2f;
            }
        }
    }
}
