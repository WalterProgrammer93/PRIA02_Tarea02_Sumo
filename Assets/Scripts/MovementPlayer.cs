using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class MovementPlayer : NetworkBehaviour
{
    [Header("Movimiento")]
    public float moveForce = 5f;
    public float maxSpeed = 50f;
    private Rigidbody rb;
    private Renderer render;

    public override void OnNetworkSpawn() {

        base.OnNetworkSpawn();

        // Solo el servidor ejecuta este bloque
        if (IsServer) {
            Vector3 randomPos = new Vector3(
                Random.Range(-5f, 5f), 2f, Random.Range(-5f, 5f));
            
            transform.position = randomPos;
            
        }
        ChangeColorRandomRpc();
    }

    /*IEnumerator Start() {
        yield return new WaitForSeconds(2);

        if (IsServer) {
            transform.position += Vector3.forward * 5;
        }
    }*/
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        render = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!IsOwner) return;
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(h, 0, v) * moveForce;
        //rb.AddForce(force, ForceMode.Force);

        if (direction.sqrMagnitude > 0.01f)
            MoveRequestRpc(direction);
    }

    [Rpc(SendTo.Server)]
    private void MoveRequestRpc(Vector3 direction) {

        //Aplicar fuerza en servidor
        rb.AddForce(direction * moveForce, ForceMode.Force);

        //Limitar velocidad
        if (rb.linearVelocity.magnitude > maxSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        
        // Enviar posición a todos los clientes (incluido host)
        UpdatePositionClientRpc(transform.position);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void UpdatePositionClientRpc(Vector3 pos) {

        if (IsServer) return;
        transform.position = pos;
    }

    public void ChangeColorRandomRpc() {
        if (render != null)
            render.material.color = new Color(Random.value, 
            Random.value, Random.value);
    }
}
