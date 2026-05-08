using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    // Start is called before the first frame update

    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       if(Input.GetKeyDown(KeyCode.Space)) 
       {
        transform.position = new Vector3(transform.position.x,1f,transform.position.z);
       }
       
    }

    public void OnCollisionEnter(Collision choque)
    {
          if (choque.gameObject.CompareTag("Helice")) 
    {
        Destroy(gameObject); 
    }
    }
}
