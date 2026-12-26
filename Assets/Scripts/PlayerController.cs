using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting;
using Unity.Cinemachine;
using UnityEngine.AI;

//=========================================
//
//Currently player movement direction is tied to world coordinates. Meaning, when W is pressed, the player moves in the Pos_Z direction.
//I want the movement to be tied to the model's local axes. So, when the player is rotated at, say, 30 deg from the starting position,
// (player points in Pos_Z in starting pos) and W is pressed (move forward) the player should head forward based on local space, ergo,
// 'moving forward' means moving at a vector rotated by 30 deg from the Pos_Z axis.
//
//TODO:
//1. [DONE] Make player keep the last dir that they moved in (current behaviour - when all keys are released, player instantly looks in Pos_Z)
//2. [DONE] Make camera reset horizontal angle via CAPS LOCK to player direction, not 0f deg.
//3. [] Make the camera also reset vertically.

//SWITCH TO MOVEMENT_SETUP BRANCH
//4. [] Make the player move in desired directions based on local axes, not global. When W is pressed, moveDir(1, 0) shouldn't always mean moving in Pos_Z.
//=========================================

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] 
    private Camera camera;
    [SerializeField]
    private CinemachineOrbitalFollow orbitalFollow;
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
        orbitalFollow.HorizontalAxis.Center = Mathf.DeltaAngle(0f, transform.eulerAngles.y);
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

    public void OnTarget(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            orbitalFollow.HorizontalAxis.Center = Mathf.DeltaAngle(transform.rotation.y , transform.eulerAngles.y);
            orbitalFollow.HorizontalAxis.TriggerRecentering();
            return;
        }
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

        if (!(moveDir.x == 0f && moveDir.y == 0f))
        {
            Debug.Log($"Dir_X: {moveDir.x} --- Dir_Y {moveDir.y} === Timer: {timer}");
            Quaternion rotTarget = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotTarget, rotationSpeed * Time.deltaTime);
        }

        //this check seems entirely meaningless, unless I'm missing something
        if(dir.sqrMagnitude > 0)
        {
            //Quaternion rotTarget = Quaternion.LookRotation(dir);
            //transform.rotation = Quaternion.RotateTowards(transform.rotation, rotTarget, rotationSpeed * Time.deltaTime);
        }
    }
}