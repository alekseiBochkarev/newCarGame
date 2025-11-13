using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestScript : MonoBehaviour
{
    WheelJoint2D[] wheelJoints;
    JointMotor2D frontWheel;
    JointMotor2D backWheel;

    //GameObject prefcarclon;
    //public GameObject Ship;

    public GameObject pnlShip;
    public GameObject aparel;
    private Vector3 velocity = Vector3.zero;
    public int n = 0;
    public int x;

    public float maxSpeed = 300f;
    public float maxBackSpeed = -300f;
    public float acceleration = -100f;
    public float deacceleration = 100f;
    public float brakeForce = -300f;
    public float gravity = 9.8f;
    public float angleCar = 0f;

    public bool accelclickedIs = false;
    public bool brakeclickedIs = true;

    public void Acceler()
    {
        accelclickedIs = true;
        brakeclickedIs = false;
    }

    public void Deacceler()
    {
        accelclickedIs = false;
        brakeclickedIs = true;
    }

    public void Braker()
    {
        brakeclickedIs = true;
    }

    //public void DeBraker()
    //{
    //    brakeclickedIs = false;
    //}
    public void goShip()
    {
        Main.Money -= 1000;
        n += 1;
        pnlShip.SetActive(false);
    }


    void FixedUpdate()
    {
        angleCar = transform.localEulerAngles.z;

        frontWheel.motorSpeed = backWheel.motorSpeed;

        if (brakeclickedIs == false)
        {
                if (accelclickedIs == true)
                {
                    backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (acceleration - gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, maxSpeed + gravity * Mathf.PI * (angleCar / 180) * 80 * 2, maxBackSpeed);
                }
                else if (backWheel.motorSpeed < 0)
                {
                    backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (deacceleration - 2.5f * gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, maxSpeed + gravity * Mathf.PI * (angleCar / 180) * 80 * 2, 0);
                }
                else if (backWheel.motorSpeed > 0)
                {
                    backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (-deacceleration - 2.5f * gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, 0, maxBackSpeed);
                }
                else if (angleCar < 0)
                {
                    backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (deacceleration - 2.5f * gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, maxSpeed + gravity * Mathf.PI * (angleCar / 180) * 80 * 2, 0);
                }
                else
                {
                    backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (-deacceleration - 2.5f * gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, 0, maxBackSpeed);
                }

            //else if (backWheel.motorSpeed < 0)
            //{
            //    backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (deacceleration - 2.5f * gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, maxSpeed + gravity * Mathf.PI * (angleCar / 180) * 80 * 2, 0);
            //}
            //else if (backWheel.motorSpeed > 0)
            //{
            //    backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (-deacceleration - 2.5f * gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, 0, maxBackSpeed);
            //}
            //else if (angleCar < 0)
            //{
            //    backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (deacceleration - 2.5f * gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, maxSpeed + gravity * Mathf.PI * (angleCar / 180) * 80 * 2, 0);
            //}
            //else
            //{
            //    backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - (-deacceleration - 2.5f * gravity * Mathf.PI * (angleCar / 180) * 80) * Time.deltaTime, 0, maxBackSpeed);
            //}
        }
        else
        {
            if (backWheel.motorSpeed > 0)
            {
                backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed - brakeForce * Time.deltaTime, 0, maxBackSpeed);
            }
            else if (backWheel.motorSpeed < 0)
            {
                backWheel.motorSpeed = Mathf.Clamp(backWheel.motorSpeed + brakeForce * Time.deltaTime, maxSpeed, 0);
            }
        }
        wheelJoints[1].motor = backWheel;
        wheelJoints[0].motor = frontWheel;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("player"))
        {
            GameObject.Find("Main Camera").GetComponent<Movecar>().Braker();
            pnlShip.SetActive(true);
            aparel.SetActive(true);
        }
        if (other.CompareTag("prichal"))
        {
            GameObject.Find("Main Camera").GetComponent<Movecar>().DeBraker();
            n -= 1;  
        }
       
    }
    void Start()
    {
        wheelJoints = gameObject.GetComponents<WheelJoint2D>();
        frontWheel = wheelJoints[0].motor;
        backWheel = wheelJoints[1].motor;
    }

    
    void Update()
    {

    }
}
