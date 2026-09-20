using System.Collections;
using System.Collections.Specialized;
using System.Security.Cryptography;
using System.Xml;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{

    private float speed = 7f;
    private float angleToPoint = 0f;
    //private float dashDistance = 15f;
    private float timer = 0f;
    private Vector2 mousePos = new Vector2(0, 0);
    private Vector3 dir = new Vector3(0,0,0);
    private float distToPoint = 0f;
    private RaycastHit targetPoint = new RaycastHit();
    [SerializeField]
    private PlayerCamera camera;

    //player movement state
    private bool reachedPoint = true;
    

    private CharacterController controller;
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        reachedPoint = false;

        if(camera.CastRay(mousePos, out targetPoint))
        {
            Vector3 clickDir = new Vector3(targetPoint.point.x - transform.position.x , 0 , targetPoint.point.z - transform.position.z);
            dir = clickDir.normalized;
            distToPoint = clickDir.magnitude;
            
            float deltaX = targetPoint.point.x - transform.position.x;
            float deltaZ = targetPoint.point.z - transform.position.z;
            angleToPoint = Mathf.Atan2(deltaX, deltaZ) * Mathf.Rad2Deg;

            Debug.Log($"Point clicked: {targetPoint.point}, clickDir normalized: {dir}, time --- {timer}");
        }
    }

    public void OnMouseMove(InputAction.CallbackContext context)
    {
        //mousePos = Mouse.current.position.ReadValue();
        mousePos = context.ReadValue<Vector2>();
    }

    public void OnInterrupt(InputAction.CallbackContext context)
    {
        InterruptMovement();
    }

    public void OnAbility_Q(InputAction.CallbackContext context)
    {
        
    }

    public void OnSpacebar(InputAction.CallbackContext context)
    {
        Vector3 cameraPos = new Vector3(transform.position.x, 0, transform.position.z);
        camera.SetPosition(cameraPos);
    }

    private void InterruptMovement()
    {
        dir = new Vector3(0, 0, 0);
        reachedPoint = true;
        distToPoint = 0f;
    }
    
    private void InterruptDash()
    {
        
    }

    void Update()
    {
        timer += Time.deltaTime;

        transform.rotation = Quaternion.Euler(0f, angleToPoint, 0f);

        //updating player movement
        if (distToPoint >= 0.1f && reachedPoint == false) {
            controller.Move(dir * speed * Time.deltaTime);
            Vector3 clickDir = new Vector3(targetPoint.point.x - transform.position.x , 0 , targetPoint.point.z - transform.position.z);
            distToPoint = clickDir.magnitude;

            


            return;
        }

        InterruptMovement();
    }
}
