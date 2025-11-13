using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomRadar : MonoBehaviour
{
    public GameObject radar;
    public GameObject znak;
    public int rr;

    void Start()
    {
        rr = Random.Range(0, 2);

        switch (rr)
        {
            case 0:
                radar.SetActive(false);
                break;
            case 1:
                znak.SetActive(false);
                break;
        }
    }

}
