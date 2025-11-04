using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExerciseTwo : MonoBehaviour
{
    [SerializeField] private int valueN;
    [SerializeField] private int valueX;
    [SerializeField] private int valueY;
    void Start()
    // Chiamo le mie funzioni in start
    {
        printEven();
        printMultiple();
    }
    void printEven()
    {
        if (IsEven(valueN)) // Chiamo la funzione in riferimento alla mia variabile int "valueN".
        {
            Debug.Log(valueN + " e' PARI!");
        }
        else
        {
            Debug.Log(valueN + " e' DISPARI!");
        }
    }
    void printMultiple()
    {
        if (IsMultipleOf(valueX, valueY)) // Chiamo la funzione in riferimento alle mie variabili int "valueX, valueY".
        {
            Debug.Log(valueY + " e' multiplo di " + valueX + " ! ");
        }
        else
        {
            Debug.Log(valueY + " NON e' multiplo di " + valueX + " ! ");
        }
    }
    bool IsEven(int number) // Ho creato la mia componente IsEven.
    {
        if (number % 2 == 0) // Controllo se il mio intero "number" risulta pari o dispari.
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    bool IsMultipleOf(int baseNumber, int multiple) // Ho creato la mia componente IsMultipleOf.
    {
        if (multiple % baseNumber == 0) // Controllo se "multiple" e' un multiplo di "baseNumber".
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
