using UnityEngine;
using System.Collections;
using System;
using UnityEngine.Rendering;

public class NewMonoBehaviourScript : MonoBehaviour
{
    Coroutine coroutine;
    public GameObject Candy;
    Vector3 vec;
    void Start()
    {
        StartCoroutine(Method());
        coroutine =StartCoroutine(CandyMove());
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            StopCoroutine(coroutine);
        }
        transform.Rotate(vec);
    }
    IEnumerator Method()
    {
        int n = 0;
        Debug.Log("hello");
        yield return new WaitForSeconds(2.0f);
        Debug.Log("wolrd");
        yield return null;
        while (n < 100)
        {
            Debug.Log(n++);
            yield return null;
        }
    }
    IEnumerator CandyMove()
    {
        vec.x = 1;
        yield return new WaitForSeconds(2.0f);
        vec.x = 0;
        vec.y = 1;
        yield return new WaitForSeconds(5f);
        vec.y = 0;
        vec.z = 1;
        yield return new WaitForSeconds(5f);
    }
}
