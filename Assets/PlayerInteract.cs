using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] float maxRangeZ;
    [SerializeField] Vector3 ofset = new();

    [Header("Aim")]
    [SerializeField] bool isHover = false;

    [Header("Ref")]
    [SerializeField] InputActionReference Controls;


    private Vector3 _maxRange = new();
    private Vector3 _startPoint = new();
    private Vector3 _endPoint = new();
    
    #region Actions
    void Update()
    {
        Vector3 rotatedRange = transform.rotation * _maxRange;

        _maxRange = new Vector3(0f, 0f, maxRangeZ);
        _startPoint = transform.position + ofset;
        _endPoint = transform.position + rotatedRange + ofset;
    }
    #endregion

    #region Interact
    //private void  gcc
    #endregion

    #region Debug
    private void OnDrawGizmos(){
        Gizmos.color = Color.red;

        Gizmos.DrawLine( _startPoint, _endPoint );

    }
    #endregion
}
