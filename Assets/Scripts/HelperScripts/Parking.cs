using System.Collections.Generic;
using UnityEngine;

public class Parking : MonoBehaviour
{
    private List<string> requiredTireTags = new List<string> { "Tyre1", "Tyre2", "Tyre3", "Tyre4" };

    private List<string> presentTireTags = new List<string>();

    public bool isCarParked = false;


    void OnTriggerEnter(Collider other)
    {
        string tireTag = other.gameObject.tag;


        if (requiredTireTags.Contains(tireTag))
        {

            if (!presentTireTags.Contains(tireTag))
            {
                presentTireTags.Add(tireTag);
                CheckParkingStatus();
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        string tireTag = other.gameObject.tag;


        if (requiredTireTags.Contains(tireTag))
        {

            if (presentTireTags.Contains(tireTag))
            {
                presentTireTags.Remove(tireTag);
                CheckParkingStatus();
            }
        }
    }

    private void CheckParkingStatus()
    {
        if (presentTireTags.Count == requiredTireTags.Count)
        {
            if (!isCarParked)
            {
                isCarParked = true;
            }
        }
        else
        {
            if (isCarParked)
            {
                isCarParked = false;
            }
        }
    }
}