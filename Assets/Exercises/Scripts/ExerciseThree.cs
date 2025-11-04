using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExerciseThree : MonoBehaviour
{
    [SerializeField] private int dimensione;
    [SerializeField] private int minimo;
    [SerializeField] private int massimo;
    void Start()
    {
        int[] array = GeneraArray(dimensione, minimo, massimo);
        StampaArray(array);
        int min = TrovaMinimo(array);
        Debug.Log("Il numero piu' piccolo e' " + min);
        int max = TrovaMassimo(array);
        Debug.Log("Il numero piu' grande e' " + max);
    }
    int[] GeneraArray(int dimensione, int minimo, int massimo)
    {
        int[] array = new int [dimensione];
        for (int i= 0; i<array.Length; i++)
        {
            array [i] = Random.Range (minimo, massimo);
        }
        return array;
    }
    void StampaArray(int[] array)
    {
        for (int i= 0; i < array.Length; i++)
        {
            Debug.Log(array [i]);
        }
    }
    int TrovaMinimo(int[] array)
    {
        int minimo = array[0];
        for (int i=0;  i<array.Length; i++)
        {
            if (array[i] < minimo)
            {
                minimo = array[i];
            }
        }
        return minimo;
    }
    int TrovaMassimo(int[] array)
    {
        int massimo = array[0];
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] > massimo)
            {
                massimo = array[i];
            }
        }
        return massimo;
    }
}