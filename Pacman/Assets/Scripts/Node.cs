using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class Node : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Vector3 pos = transform.position;
        float nodeSpacing = 1;

        for (int i = 0; i < 26;  i++)
        {
            pos.x = pos.x + nodeSpacing;
            Instantiate(gameObject, pos, transform.rotation);

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
