using System;
using UnityEngine;

public class Element : MonoBehaviour
{
    public Action<int> collected;
    public int ID;


    private void Update()
    {
        transform.localEulerAngles = new Vector3(0.0f, transform.eulerAngles.y + 17.0f * Time.deltaTime, 0.0f);
    }

    private void OnTriggerEnter()
    {
        collected.Invoke(ID);
    }
}
