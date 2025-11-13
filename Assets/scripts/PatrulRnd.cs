using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrulRnd : MonoBehaviour
{
    public GameObject Position1;
    public GameObject Position2;
    public GameObject Position3;
    public GameObject Position4;
    //public GameObject Position5;
    public int rp;

    void Start()
    {
        rp = Random.Range(0, 4);

        switch (rp)
        {
            case 0:
                Position2.SetActive(false);
                Position3.SetActive(false);
                Position4.SetActive(false);
                //Position5.SetActive(false);
                break;
            case 1:
                Position1.SetActive(false);
                Position3.SetActive(false);
                Position4.SetActive(false);
                //Position5.SetActive(false);
                break;
            case 2:
                Position1.SetActive(false);
                Position2.SetActive(false);
                Position4.SetActive(false);
                //Position5.SetActive(false);
                break;
            case 3:
                Position1.SetActive(false);
                Position2.SetActive(false);
                Position3.SetActive(false);
                //    Position5.SetActive(false);
                break;
                //case 4:
                //    Position1.SetActive(false);
                //    Position2.SetActive(false);
                //    Position3.SetActive(false);
                //    Position4.SetActive(false);
                //    break;
        }
    }


}