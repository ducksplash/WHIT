using System;
using UnityEngine;

public class StopNoraTrigger : MonoBehaviour
{
    public void OnTriggerEnter(Collider other)
    {
        Player.Instance.EndAutonomousMode();
        GameMaster.Instance.PLAYERBUSY = true;
    }
}
