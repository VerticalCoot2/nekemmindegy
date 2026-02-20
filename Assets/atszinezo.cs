using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Windows.Speech;

public class atszinezo : MonoBehaviour
{
    private void Start()
    {
        GetComponent<Renderer>().material.color = Color.blue;
    }

    private float speed = 0.5f;

    private void FixedUpdate()
    {
        // 1. Calculate the Hue based on time (loops between 0.0 and 1.0)
        float hue = Mathf.Repeat(Time.time * speed, 1f);
        // 3. Apply it to your material with Maximum Saturation (1f) and Value (1f)
        GetComponent<Renderer>().material.color = Color.HSVToRGB(hue, 1f, 1f);
    }
    private void OnTriggerEnter(Collider other)
    {
        switch(other.gameObject.name)
        {
            case "Player":
                other.gameObject.GetComponent<PlayerScrpt>().Recolor();
                break;
        }
    }
}
