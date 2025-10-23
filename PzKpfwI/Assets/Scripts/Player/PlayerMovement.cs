using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movemet")]
    [SerializeField] private float _forwardSpeed;
    [SerializeField] private float _horizontalKeyboardSpeed;
    [SerializeField] private float _horizontalPointerSpeed;
    [SerializeField] private float _horizontalLimit;

    [Header("Input")]
    [SerializeField] private KeyCode _moveLeft;
    [SerializeField] private KeyCode _moveRight;

    private Vector3 _targetPosition;

    private Camera _mainCamera;

    private void Start()
    {
        _targetPosition = transform.position;
        _mainCamera = Camera.main;
    }

    private void Update()
    {
        MoveForward();
        HandleKeyboardInput();
        HandlePointerInput();
    }


    private void MoveForward()
    {
        transform.Translate(transform.forward * _forwardSpeed * Time.deltaTime);
    }
    private void HandleKeyboardInput()
    {
        float moveX = 0f;

        if (Input.GetKey(_moveLeft))
        {
            moveX = -1;
        } 
        else if (Input.GetKey(_moveRight))
        {
            moveX = 1;
        }

        if (moveX != 0)
        {
            _targetPosition += Vector3.right * moveX * _horizontalKeyboardSpeed * Time.deltaTime;
            _targetPosition.x = Mathf.Clamp(_targetPosition.x, -_horizontalLimit, _horizontalLimit);

            Vector3 finalTargetPosition = new Vector3(_targetPosition.x, transform.position.y, transform.position.z);

            transform.position = Vector3.Lerp(transform.position, finalTargetPosition, 0.2f);
        }
    }

    private void HandlePointerInput()
    {
        Vector2 screenPosition = Vector2.zero;
        bool isActive = false;

        if (Input.touchCount > 0)
        {
            screenPosition = Input.GetTouch(0).position;
            isActive = true;
        }
        else if (Mouse.current.leftButton.isPressed)
        {
            screenPosition = Mouse.current.position.ReadValue();
            isActive = true;
        }

        if (isActive == false) return;
        
        Ray ray = _mainCamera.ScreenPointToRay(screenPosition);
        Plane plane = new Plane(Vector3.up, Vector3.zero);
        
        if (plane.Raycast(ray, out float enter))
        {
            Vector3 worldPoint = ray.GetPoint(enter);
            float targetX = Mathf.Clamp(worldPoint.x, -_horizontalLimit, _horizontalLimit);

            Vector3 newPos = new Vector3(targetX, transform.position.y, transform.position.z);

            transform.position = Vector3.Lerp(transform.position, newPos, _horizontalPointerSpeed);

            _targetPosition = transform.position;

        }
    }


}
