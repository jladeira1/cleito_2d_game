using UnityEngine;

public class Tiro : MonoBehaviour
{
    public GameObject tiro;
    public Transform firepoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Shoot();
    }
    void Shoot()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            Instantiate(tiro, firepoint.position, firepoint.rotation);
        }
    }

}
