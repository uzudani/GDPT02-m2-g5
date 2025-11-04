using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExerciseFive : MonoBehaviour
{
    [SerializeField] private int dimensione;
    [SerializeField] private int minimo;
    [SerializeField] private int massimo;
    [SerializeField] private int dim;

    void Start()
    {
        int[] arrayIniziale = GeneraArray(dimensione, minimo, massimo); //Array iniziale
        StampaArray(arrayIniziale);

        int[] arrayModificato = CambiaDimensioneArray(arrayIniziale, dim); //Array basato su dim
        StampaArray(arrayModificato);
    }
    int[] GeneraArray(int dimensione, int minimo, int massimo)
    {
        int[] array = new int[dimensione];
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = Random.Range(minimo, massimo); //Genero numeri randomici basandomi sui valori nell'inspector
        }
        return array;
    }
    void StampaArray(int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            Debug.Log(array[i]);
        }
    }
    int[] CambiaDimensioneArray(int[] array, int dim)
    {
        if (dim == array.Length)
        {
            return array;
        }

        int[] nuovoArray = new int[dim];
        int elementi = 0;

        if (dim < array.Length)
        {
            elementi = dim; // Sto rimpicciolendo
            Debug.Log("Array rimpicciolito: ");
        }
        else
        {
            elementi = array.Length; //Sto ingrandendo
            Debug.Log("Array ingrandito: ");
        }
        for (int i = 0; i < elementi; i++)
        {
            nuovoArray[i] = array[i];
        }
        return nuovoArray;
    }
}





