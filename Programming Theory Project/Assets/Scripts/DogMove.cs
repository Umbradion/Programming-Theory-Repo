using UnityEngine;

public class DogMove : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Rigidbody dogRb;
    public float speed = 1.5f;
    GuardZone1 guardZoneScript;
    public bool guarded1 = true;
    private int direction = 1; // 1 para derecha, -1 para izquierda
    private float xMin = 7.0f; // Límite derecho 
    private float xMax = 13.0f; // Límite izquierdo
    GameObject player;
    private Transform playerTransform;
    private float chaseSpeed = 2.0f;

    void Start()
    {
        dogRb = GetComponent<Rigidbody>();
        guardZoneScript = GameObject.Find("Guard1").GetComponent<GuardZone1>();
    }
    void SearchPlayer()
    {
        // Buscar el objeto del jugador por su etiqueta
        player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }
    // Update is called once per frame
    void Update()
    {
        // Mantener la busqueda del jugador
        SearchPlayer();
        // Si existe el GuardZone1 y el jugador está dentro, no moverse
        if (guardZoneScript.playerInGuardZone1 == false)
        {

            // Mover en X
            transform.Translate(Vector3.right * direction * speed * Time.deltaTime, Space.World);

            // Cambiar dirección al llegar a los límites
            if (transform.position.x >= xMax && direction == 1)
                direction = -1;
            else if (transform.position.x <= xMin && direction == -1)
                direction = 1;
        }
        else if (guardZoneScript.playerInGuardZone1 == true)
        {
            Vector3 target = new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z);
            transform.position = Vector3.MoveTowards(transform.position, target, speed * chaseSpeed * Time.deltaTime);
        }
    }
}
