using UnityEngine;
using System.Collections;
public class Order : MonoBehaviour
{
    void Start()
    {
        Debug.Log("A");
        StartCoroutine(Run());
        Debug.Log("B");
    }

    IEnumerator Run()
    {
        Debug.Log("C");
        yield return new WaitForSeconds(1f);
        Debug.Log("D");
    }

}
