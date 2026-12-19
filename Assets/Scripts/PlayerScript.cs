using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    CharacterController controller;
    const float DEATH_Y = 24;

    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y <= DEATH_Y)
        {
            SceneManager.LoadScene(0);
        }
    }

    // OnCollisionEnter - for rigidbody/collider collisions
    // This is for controller collisions
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (
            hit.gameObject.CompareTag("Car")
            
        )
        {
            SceneManager.LoadScene(0);
        }

        if (hit.gameObject.CompareTag("Platform"))
        {
            var platformSpeed = hit.gameObject.GetComponent<PlatformScript>().speed;

            // TODO: find modifier (difference between character controller and transform speeds)
            controller.Move(hit.transform.forward * platformSpeed * Time.deltaTime);
        }
    }
}
