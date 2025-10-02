using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] GameObject player;

    private void Update()
    {
        if(player.transform.position.y >= -2)
        {

        this.transform.position = new Vector3(this.transform.position.x, player.transform.position.y + 2, this.transform.position.z);
        }
    }
}
