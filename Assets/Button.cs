using System;
using UnityEngine;
using UnityEngine.Events;

public class Button : MonoBehaviour
{
    public UnityEvent buttonPressed;

    public void Press()
    {
        buttonPressed.Invoke();
    }
}
