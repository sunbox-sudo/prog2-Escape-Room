using Unity.VisualScripting;
using UnityEngine;

public class Door : MonoBehaviour
{

    [SerializeField] bool trigger = false;
    [SerializeField] bool isOpen = false;
    public void ChangeState()
    {
        isOpen = !isOpen;
        Debug.Log("Door is now " + (isOpen ? "open" : "closed"));
    }

}
