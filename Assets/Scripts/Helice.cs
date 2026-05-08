using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Helice : MonoBehaviour
{
    public float velocidadGiro = 100f;
    public float aceleracion = 10f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
         velocidadGiro += aceleracion * Time.deltaTime;
        transform.Rotate(0, velocidadGiro * Time.deltaTime, 0);
    }
}
