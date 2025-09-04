using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainCamera : MonoBehaviour
{
    private void Awake()
    {
        if(GameObject.Find("MainCamera") != null && GameObject.Find("MainCamera") != gameObject)
        {
            Destroy(gameObject);
        }
    }
}
