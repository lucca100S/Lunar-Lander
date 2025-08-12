using UnityEngine;

public class SpaceShip : MonoBehaviour
{
    float forceIntensity = 10f;
    float maxFuel = 100;
    float fuelConsumption = 8.5f;
    float fuelRecharge = 25;
    Rigidbody rb;
    Vector3 velocity;
    bool hasCollided = false;
    
    public float velocityLimit = 5f;
    public float gravity = 1.62f;
    public float fuel = 100;
    public Vector3 spawnPosition;
    public ParticleSystem explosionVFX;
    public ParticleSystem[] verticalJets;
    public ParticleSystem[] horizontalJets;
    public AudioSource[] sfxs;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Physics.gravity = new Vector3 (0, -gravity, 0);
        rb = GetComponent<Rigidbody>();
        rb.sleepThreshold = 0;
    }

    private void FixedUpdate()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        if (fuel > 0 && !GameManager.instance.gameOver && !hasCollided)
        {
            rb.AddForce(forceIntensity * horizontalInput * Camera.main.transform.right);
            rb.AddForce(forceIntensity * verticalInput * Vector3.up);

            fuel = Mathf.Clamp(fuel - ((Mathf.Abs(horizontalInput) + Mathf.Abs(verticalInput)) * fuelConsumption * Time.fixedDeltaTime), 0, maxFuel);
            
            UpdateFuelSlider();
            
            if (horizontalInput > 0)
            {
                horizontalJets[0].Play();
            }
            else
            {
                horizontalJets[0].Stop();
            }

            if (horizontalInput < 0)
            {
                horizontalJets[1].Play();
            }
            else
            {
                horizontalJets[1].Stop();
            }


            if (verticalInput > 0)
            {
                StartVerticalJets();
            }
            else
            {
                StopVerticalJets();
            }

            if (horizontalInput != 0 || verticalInput > 0)
            {
                sfxs[0].mute = false;
            }
            else
            {
                sfxs[0].mute = true;
            }
        }

        if (fuel <= 0)
        {
            sfxs[0].mute = true;
            StopVerticalJets();
            horizontalJets[0].Stop();
            horizontalJets[1].Stop();
        }
        
        velocity = rb.linearVelocity;
        UIController.instance.UpdateSpeedText(Mathf.Clamp(velocity.magnitude, 0, 1000));
        //Debug.Log(velocity.magnitude);
    }

    bool CheckLand()
    {
        return velocity.magnitude > velocityLimit;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (CheckLand() && !hasCollided) // Checa se a velocidade passa da velocidade maxima
        {
            hasCollided = true;
            GameManager.instance.Damage();
            GetComponentInChildren<MeshRenderer>().enabled = false;
            rb.linearVelocity = Vector3.zero;
            explosionVFX.Play();
            sfxs[0].mute = true;
            StopVerticalJets();
            horizontalJets[0].Stop();
            horizontalJets[1].Stop();
            sfxs[1].Play();
            Invoke("Respawn", 2.5f);
        }
        else
        {
            if (collision.gameObject.CompareTag("Platform"))
            {
                GameManager.instance.Score();
            }
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("FuelStation"))
        {
            fuel = Mathf.Clamp(fuel + fuelRecharge * Time.deltaTime, 0, maxFuel);
            UpdateFuelSlider();
        }
    }

    void Respawn()
    {
        if (!GameManager.instance.gameOver)
        {
            transform.position = spawnPosition;
            GetComponentInChildren<MeshRenderer>().enabled = true;
            fuel = maxFuel;
            hasCollided = false;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void UpdateFuelSlider()
    {
        UIController.instance.fuelSlider.value = fuel;
    }

    void StartVerticalJets()
    {
        foreach(ParticleSystem jet in verticalJets)
        {
            jet.Play();
        }
    }

    void StopVerticalJets()
    {
        foreach (ParticleSystem jet in verticalJets)
        {
            jet.Stop();
        }
    }
}
