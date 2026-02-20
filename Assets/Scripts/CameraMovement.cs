using Cinemachine;
using System.Globalization;
using UnityEngine;
//using static UnityEditor.Experimental.GraphView.GraphView;
using Unity.Netcode;

public class CameraFollow : NetworkBehaviour
{
    GameObject[] Players;
    CinemachineVirtualCamera VirtualCamera;
    GameObject myPlayer;
    private void Update()
    {
        VirtualCamera = GetComponent<CinemachineVirtualCamera>();
        Players = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject player in Players)
        {
            if (IsOwner)
            {
                myPlayer = player;
            }
        }
        VirtualCamera.Follow = myPlayer.transform;
        VirtualCamera.LookAt = myPlayer.transform;
    }
    /*public Transform target;  // The player's transform to follow
    public float smoothSpeed = 0.125f;  // Adjust the smoothness of camera movement

    void LateUpdate()
    {
            Vector3 desiredPosition = new Vector3(target.position.x, target.position.y, transform.position.z);
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = smoothedPosition;
    }*/
}
