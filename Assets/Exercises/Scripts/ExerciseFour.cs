using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExerciseFour : MonoBehaviour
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
        TrovaMinimi2(array);
        TrovaMassimi2(array);
    }
    int[] GeneraArray(int dimensione, int minimo, int massimo)
    {
        int[] array = new int[dimensione];
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = Random.Range(minimo, massimo);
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
    int TrovaMinimo(int[] array)
    {
        int minimo = array[0];
        for (int i = 0; i < array.Length; i++)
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
    void TrovaMinimi2(int[] array)
    {
        int min1 = int.MaxValue;
        int min2 = int.MaxValue;

        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] < min1)
            {
                min2 = min1;
                min1 = array[i];
            }
            else if (array[i] < min2)
            {
                min2 = array[i];
            }
        }
        Debug.Log("I due numeri piu' piccoli sono: " + min1 + " e " + min2);
    }
    void TrovaMassimi2(int[] array)
    {
        int max1 = int.MinValue;
        int max2 = int.MinValue;

        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] > max1)
            {
                max2 = max1;
                max1 = array[i];
            }
            else if (array[i] > max2)
            {
                max2 = array[i];
            }
        }
        Debug.Log("I due numeri piu' grandi sono: " + max1 + " e " + max2);
    }
}
