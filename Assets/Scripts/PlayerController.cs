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
    //private float dashDistance = 15f;
    private float timer = 0f;
    private Vector2 mousePos = new Vector2(0, 0);
    private Vector3 dir = new Vector3(0,0,0);

    private CharacterController controller;
    [SerializeField]
    private Camera camera;
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        Ray click_ray = camera.ScreenPointToRay(mousePos);
        if(Physics.Raycast(click_ray, out RaycastHit hit))
        {
            Vector3 clickDir = new Vector3(hit.point.x - transform.position.x , 0 , hit.point.z - transform.position.z);
            dir = clickDir.normalized;
            Debug.Log($"Point clicked: {hit.point}, clickDir normalized: {dir}, time --- {timer}");
        }
    }

    public void OnMouseMove(InputAction.CallbackContext context)
    {
        //mousePos = Mouse.current.position.ReadValue();
        mousePos = context.ReadValue<Vector2>();
    }

    public void OnAbility_Q(InputAction.CallbackContext context)
    {
        
    }

    void Update()
    {
        timer += Time.deltaTime;

        //updating player movement
        controller.Move(dir * speed * Time.deltaTime);
    }
}
