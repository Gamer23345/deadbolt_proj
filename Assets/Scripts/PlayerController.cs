using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] 
    private Camera camera;
    [SerializeField, Min(0)]
    private float speed = 5f;
    [SerializeField, Range(90f, 2160f)]
    private float rotationSpeed = 800f;
    private float timer = 0f;
    private Vector2 moveDir = new Vector2(0, 0);


    //mouse variables
    private Vector2 mousePos = new Vector2(0, 0);
    private Vector3 dir = new Vector3(0,0,0);

    private CharacterController controller;
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Awake()
    {
    }


    //KEYBOARD METHODS
    public void OnMove(InputAction.CallbackContext context)
    {
        moveDir = context.ReadValue<Vector2>();
    }

    public void OnAbility_Q(InputAction.CallbackContext context)
    {
        
    }

    public void OnSpacebar(InputAction.CallbackContext context)
    {

    }

    //MOUSE METHODS
    public void OnClick(InputAction.CallbackContext context)
    {

    }

    public void OnMouseMove(InputAction.CallbackContext context)
    {
        mousePos = context.ReadValue<Vector2>();   
    }


    void Update()
    {   
        //ticking forward the timer
        timer += Time.deltaTime;

        //moving player
        Vector3 dir = new Vector3(moveDir.x, 0, moveDir.y);
        controller.Move(dir * speed * Time.deltaTime);

        if(dir.sqrMagnitude > 0)
        {
            Quaternion rotTarget = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotTarget, rotationSpeed * Time.deltaTime);
        }
    }
}