using JetBrains.Annotations;
using TMPro;
using UnityEngine;

public class contador_muertes : MonoBehaviour
{
    public TMP_Text textoContador;
    public GameObject mensajeFinal;
    public int muertes = 0;
    public int muertesObjetivo = 2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ActualizarTexto();

        if (mensajeFinal != null)
            mensajeFinal.gameObject.SetActive(false);
    }
    public void SumarMuerte()
    {
        muertes++;
        ActualizarTexto();

        if (muertes >= muertesObjetivo)
            MostrarMensajeFinal();

    }
    public void ActualizarTexto()
    {
        textoContador.text = "Muertes:" + muertes;
    }

    public void MostrarMensajeFinal()
    {
        if (mensajeFinal != null)


            mensajeFinal.gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
  
}

