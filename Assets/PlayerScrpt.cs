using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScrpt : MonoBehaviour
{
    [SerializeField] List<Color> colors = new List<Color> { Color.red, Color.blue, Color.cyan, Color.green };
    [SerializeField] private float screenWidth = Screen.width;
    void Start()
    {
        Recolor();
    }

    public void Recolor()
    {
        Color randomColor = colors[UnityEngine.Random.Range(0, colors.Count)];
        GetComponent<Renderer>().material.color = randomColor;
    }

    // Update is called once per frame
    void Update()
    {
        PCcontrolls();
        //MobilControlls();
        if(Input.GetKey(KeyCode.Return))
        {
            Recolor();
        }
    }

    void PCcontrolls()
    {
        if (Input.GetKeyDown(KeyCode.A) && transform.position.x > -1.5f)
        {
            transform.position += Vector3.left;
        }
        if (Input.GetKeyDown(KeyCode.D) && transform.position.x < 1.5f)
        {
            transform.position += Vector3.right;
        }
    }

    void MobilControlls()
    {
        for(int i = 0; i < Input.touchCount; i++)
        {
            if (Input.GetTouch(i).position.x < screenWidth/2 && Input.GetTouch(i).phase == TouchPhase.Ended && transform.position.x > -1.5f)
            {
                transform.position += Vector3.left;
            }

            if(Input.GetTouch(i).position.x > screenWidth / 2 && Input.GetTouch(i).phase == TouchPhase.Ended && transform.position.x < 1.5f)
            {
                transform.position += Vector3.right;
            }
        }
    }
}



//if (Convert.ToBoolean(Mathf.Abs(Input.GetAxis("Horizontal"))) && (transform.position.x > -1.5f || transform.position.x < 1.5f))
//{
//    transform.position += Vector3.right * Input.GetAxisRaw("Horizontal");
//}