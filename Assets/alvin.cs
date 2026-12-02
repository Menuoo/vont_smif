using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class alvin : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Hammer h = other.gameObject.GetComponent<Hammer>();
        if (h != null)
        {
            h.AlvIN(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Hammer h = other.gameObject.GetComponent<Hammer>();
        if (h != null)
        {
            h.AlvIN(false);
        }
    }
}
