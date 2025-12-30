using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 15.0f;
    private Rigidbody playerRb;
    private float yTopBound = 13.5f;
    private float xBounds = 18;

    public bool isOnGround = true;
    public float jumpForce = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Moveplayer();
        ConstrainPlayerPosition();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
        }
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Game Over!");
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Powerup"))
        {
            Destroy(other.gameObject);
        }
    }

    //moves the player with standard input
    void Moveplayer()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        playerRb.AddForce(Vector3.left * speed * horizontalInput);

        if (Input.GetKeyDown(KeyCode.Space) && isOnGround)
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnGround = false;
        }
    }
  //prevents the player from moving out of the game screen
    void ConstrainPlayerPosition()
    {
        if (transform.position.y > yTopBound)
        {
            transform.position = new Vector3(transform.position.x, yTopBound, transform.position.z);
        }
        
        if(transform.position.x < -xBounds)
        {
            transform.position = new Vector3(-xBounds, transform.position.y, transform.position.z);
        }
        else if(transform.position.x > xBounds)
        {
            transform.position = new Vector3(xBounds, transform.position.y, transform.position.z);
        }

        if (transform.position.y < -8.5)
        {
            Destroy(gameObject);
        }
    }
}
