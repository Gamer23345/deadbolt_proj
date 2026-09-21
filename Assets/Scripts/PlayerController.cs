using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    private float speed = 5f;
    private float angleToPoint = 0f;
    //private float dashDistance = 15f;
    private float timer = 0f;
    private Vector2 mousePos = new Vector2(0, 0);
    private Vector3 dir = new Vector3(0,0,0);
    private Vector3 targetPoint = new Vector3(0,0,0);
    private float distToPoint = 0f;
    [SerializeField]
    private Camera camera;

    //player movement state
    private bool reachedPoint = true;
    
    [SerializeField] private GameObject pointIndicatorPrefab;

    private CharacterController controller;
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        reachedPoint = false;
        Ray clickRay = camera.ScreenPointToRay(mousePos);

        if(Physics.Raycast(clickRay, out RaycastHit hit))
        {
            Vector3 clickDir = new Vector3(hit.point.x - transform.position.x , 0 , hit.point.z - transform.position.z);
            dir = clickDir.normalized;
            distToPoint = clickDir.magnitude;
            
            targetPoint = hit.point;
            Instantiate(pointIndicatorPrefab, hit.point + Vector3.up * 0.02f, Quaternion.identity);

            float deltaX = hit.point.x - transform.position.x;
            float deltaZ = hit.point.z - transform.position.z;
            angleToPoint = Mathf.Atan2(deltaX, deltaZ) * Mathf.Rad2Deg;

            //Debug.Log($"Point clicked: {hit.point}, clickDir normalized: {dir}, time --- {timer}");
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
            Vector3 clickDir = new Vector3(targetPoint.x - transform.position.x , 0 , targetPoint.z - transform.position.z);
            distToPoint = clickDir.magnitude;



            return;
        }

        InterruptMovement();
    }
}
