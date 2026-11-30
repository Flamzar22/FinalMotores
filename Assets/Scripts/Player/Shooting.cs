using StarterAssets;
using UnityEngine;
using UnityEngine.Windows;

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
    void Start()
    {
        inputs = GetComponent<StarterAssetsInputs>();
    }

    void Update()
    {
        shootSpeedTimer -= Time.deltaTime;

        if (inputs.shoot)
        {
            if(shootSpeedTimer <= 0f)
            {
                shootSpeedTimer = shootSpeed;
                GameObject newBullet = Instantiate(bulletPrefab, bulletSpawnpoint.position, Quaternion.identity);
                newBullet.GetComponent<Rigidbody>().AddForce(bulletSpawnpoint.up * shootForce, ForceMode.Impulse);
                newBullet.GetComponent<Bullet>().damage = bulletDamage;
                Destroy(newBullet, 3f);
            }           
        }
    }
}
