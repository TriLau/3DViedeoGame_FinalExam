
using System.Collections.Generic;
using UnityEngine;

public class TargetCollection : MonoBehaviour
{
    public List<GameObject> Collection;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("CubeTarget"))
        {
            Collection.Add(other.gameObject);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("CubeTarget"))
        {
            Collection.Remove(other.gameObject);
        }
    }
}
