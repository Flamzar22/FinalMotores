using StarterAssets;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    [Header("Configs")]
    [SerializeField]private float shootSpeed;
    private float shootSpeedTimer;
    [SerializeField] private float shootForce;
    public float bulletDamage;

    [Header("References")]
    public GameObject bulletPrefab;
    public Transform bulletSpawnpoint;
    private StarterAssetsInputs inputs;
    [SerializeField] private GameObject shootParticle;
    private AudioSource audioSource;
    [SerializeField] private AudioClip shootSound;
    void Start()
    {
        inputs = GetComponent<StarterAssetsInputs>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        shootSpeedTimer -= Time.deltaTime;

        if (inputs.shoot)
        {
            if(shootSpeedTimer <= 0f)
            {
                shootSpeedTimer = shootSpeed;
                
                GameObject newParticle = Instantiate(shootParticle, bulletSpawnpoint.position, Quaternion.identity, bulletSpawnpoint);
                Destroy(newParticle, 0.2f);

                audioSource.PlayOneShot(shootSound, 0.2f);

                GameObject newBullet = Instantiate(bulletPrefab, bulletSpawnpoint.position, Quaternion.identity);
                newBullet.GetComponent<Rigidbody>().AddForce(bulletSpawnpoint.forward * shootForce, ForceMode.Impulse);
                newBullet.GetComponent<Bullet>().damage = bulletDamage;
                Destroy(newBullet, 3f);
            }           
        }
    }
}
