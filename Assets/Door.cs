using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class Door : MonoBehaviour
{

    [SerializeField] bool isOpen = false;
    [SerializeField] float opend = 0f;
    [SerializeField] float speed;

    private float start = 0f;
    private float ofset = 0f;

    public void Start()
    {
        start = transform.rotation.eulerAngles.y;
        ofset = 0f;
    }
    public void Update()
    {
        if (isOpen)
        {
            if (ofset < opend) ofset += speed * Time.deltaTime;
        }
        else { 
            if (ofset > 0) ofset -= speed * Time.deltaTime;
        }
        
        Vector3 rot = new Vector3(0f , start + ofset, 0f);
        transform.rotation = Quaternion.Euler(rot);
    }
    public void ChangeState()
    {
        isOpen = !isOpen;
        Debug.Log("Door is now " + (isOpen ? "open" : "closed"), this);
    }
}
