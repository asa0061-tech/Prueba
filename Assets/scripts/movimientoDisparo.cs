using UnityEngine;

public class movimientos : MonoBehaviour
{
    public float velocidadDeMovimiento;
    public float sensibilidadRatón;
    public GameObject prefaBala;
    public GameObject puntoDisparo;
    public float fuerzaBala = 20f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()

    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
       
    }

    // Update is called once per frame
    void Update()
    {
      
        float tecladoEnX = Input.GetAxis("Horizontal");
        float tecladoEnY = Input.GetAxis("Vertical");

        transform.Translate(tecladoEnX * velocidadDeMovimiento * Time.deltaTime, 0, tecladoEnY * velocidadDeMovimiento * Time.deltaTime);
        float movimientoX = Input.GetAxis("Mouse X");
        transform.Rotate(0, movimientoX * sensibilidadRatón, 0);

        if (Input.GetMouseButtonDown(0))
        {
            GameObject bala = Instantiate(prefaBala, puntoDisparo.transform.position, puntoDisparo.transform.rotation);

            Rigidbody rbBala = bala.GetComponent<Rigidbody>();
            rbBala.AddForce(puntoDisparo.transform.forward * fuerzaBala, ForceMode.Impulse);
            Destroy(bala, 5f);
    }
    }

}

