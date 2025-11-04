using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExerciseOne : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        for (int i =0; i<10; i++)
        {
            for (int j =0; j<10; j++)
            {
                int result = (i+1) * (j+1);
                Debug.Log((i+1) + " * " + (j+1) + " = " +  result);
            }
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
