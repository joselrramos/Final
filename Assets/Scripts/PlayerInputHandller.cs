using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Collections;


public class PlayerInputHandler : MonoBehaviour

{

    public Creature playerCreature;


    void Awake()
    {

        
    }
    void Update()
    {


        Vector3 tempMovement = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
            tempMovement += new Vector3(0, 0, 1);
        if (Input.GetKey(KeyCode.S))
            tempMovement += new Vector3(0, 0, -1);
        if (Input.GetKey(KeyCode.A))
            tempMovement += new Vector3(-1, 0, 0);
        if (Input.GetKey(KeyCode.D))
            tempMovement += new Vector3(1, 0, 0);


        playerCreature.Move(tempMovement);





        if (Input.GetKeyDown(KeyCode.R))
        {

            SceneManager.LoadScene(SceneManager.GetActiveScene().name); 

        }



    }
    

}
