using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvtostopRandom : MonoBehaviour
{
    public GameObject AvtostopNo;
    public GameObject Avtostop;
    public int rr;

    void Start()
    {
        rr = Random.Range(0, 3);

        switch (rr)
        {
            case 0:
                AvtostopNo.SetActive(false);
                break;
            case 1:
                AvtostopNo.SetActive(false);
                break;
            case 2:
                Avtostop.SetActive(false);
                break;
        }
    }
    

}
