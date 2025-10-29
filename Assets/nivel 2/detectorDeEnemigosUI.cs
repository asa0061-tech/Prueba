using UnityEngine;

public class detectorDeEnemigosUI : MonoBehaviour
{
    public GameObject prefabDestruido;
    public contador_muertes contadorDeEnemigosMuertos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created




    private void OnTriggerEnter(Collider other)
    {



        if (other.CompareTag("bala"))
        {
            RecibirDisparo();


            Destroy(other.gameObject);
            Destroy(gameObject);




            if (contadorDeEnemigosMuertos != null)
            {
                contadorDeEnemigosMuertos.SumarMuerte();
            }

        }



    }




    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void RecibirDisparo()
    {
        GameObject destruido = Instantiate(prefabDestruido, transform.position, transform.rotation);
        Rigidbody[] fragmentos = destruido.GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody rb in fragmentos)
        {
            rb.AddExplosionForce(1500f, transform.position, 5f, 1f, ForceMode.Impulse);
        }
        Destroy(destruido, 5f);
    }

 

}
