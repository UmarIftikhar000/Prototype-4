using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public float speed = 5.0f;
    public bool hasPowerup = false;
    public GameObject powerupIndicator;
    private float pushAwayStrength = 18.0f;
    private Rigidbody Rb;
    private GameObject focalPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");
    }

    // Update is called once per frame
    void Update()
    {
        float verticalInput = Input.GetAxis("Vertical");
        Rb.AddForce(focalPoint.transform.forward * speed * verticalInput * Time.deltaTime);
        powerupIndicator.transform.position = transform.position + new Vector3(0, -0.5f, 0); 
    }

    private void OnTriggerEnter(Collider other)
    {
        Destroy(other.gameObject);
        hasPowerup = true;
        powerupIndicator.gameObject.SetActive(true); 
        StartCoroutine(PowerupCountdonwRoutine());
    }

    IEnumerator PowerupCountdonwRoutine()
    {
        yield return new WaitForSeconds(6.0f);
        hasPowerup = false;
        powerupIndicator.gameObject.SetActive(false);
    } 

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && hasPowerup)
        {
            Rigidbody enemyRigidbody = collision.gameObject.GetComponent<Rigidbody>();
            Vector3 collideDirection = (collision.gameObject.transform.position - transform.position);

            enemyRigidbody.AddForce(collideDirection * pushAwayStrength, ForceMode.Impulse);
            Debug.Log("Collided with" + collision.gameObject.name + "Powerup set to " + hasPowerup);
        }
    }

        
    
}
