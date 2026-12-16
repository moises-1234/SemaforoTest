using UnityEngine;
using System.Collections;

public class ModoAuto : MonoBehaviour
{
    //Bloque de variables
    public GameObject[] bloquesColores;
    private bool flag;
    private Coroutine miCorrutina;


    //Corrutina
    private IEnumerator CorrutinaRotarAutomatico()
    {
        CambiarARojo();
        yield return new WaitForSeconds(2.5f);
        CambiarAAmarillo();
        yield return new WaitForSeconds(2.5f);
        CambiarAVerde();
        yield return new WaitForSeconds(2.5f);
        //cambio el flag para poder volver a entrar a la condición
        flag = false;
        RotarAutomatico();
    }
    //Función que llama a la corrutina
    public void RotarAutomatico()
    {
        //compruebo el flag
        if (flag == false)
        {
            //cambio el flag para evitar entradas repetidas
            flag = true;
            miCorrutina = StartCoroutine(CorrutinaRotarAutomatico());
        }       
    }

    public void DetenerCorrutinas()
    {
        //Detiene todas las corrutinas que estén activas en la escena
        StopAllCoroutines();
    }

    public void DetenerUnaCorrutina()
    {
        //Detiene la corrutina que le he especificado, en este caso miCorrutina
        StopCoroutine(miCorrutina);
        //Buena practica
        miCorrutina = null;
    }


    public void CambiarARojo()
    {
        //Enciendo el indice 0 del array de bloques, que es el rojo
        bloquesColores[0].SetActive(true);
        //Apago los indices 1 y 2 del array de bloques, que son el amarillo y el verde
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(false);       
    }
    public void CambiarAAmarillo()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(true);
        bloquesColores[2].SetActive(false);
    }
    public void CambiarAVerde()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(true);
    }
}
