using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cargo_type : MonoBehaviour
{
    public GameObject cargo;
    public int statusGruz;

    
    void Start ()
    {
        statusGruz = Main.CargoCondition;
        if (statusGruz == 0)
        {
            cargo.SetActive(false);
        }
        else
        {
            cargo.SetActive(true);
        }
    }

}
