using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Cube : MonoBehaviour
{
    public MeshRenderer Renderer;

    public InputActionAsset inputActions;
    private InputAction moveAction;

    public float cubeSpeed;

    private Vector2 moveAmount;
    private Material material;

    private void OnEnable()
    {
        inputActions.FindActionMap("Player").Enable();
    }
    private void OnDisable()
    {
        inputActions.FindActionMap("Player").Disable();
    }
    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
    }
    void Start()
    {
        transform.localScale = Vector3.one * 1.3f;

        material = Renderer.material;

        // Set initial color to middle (purple-ish blend of red and blue)
        material.color = Color.Lerp(Color.red, Color.blue, 0.5f);
    }

    void Update()
    {
        moveAmount = moveAction.ReadValue<Vector2>();

        float horizontalInput = moveAmount.x;
        float verticalInput = moveAmount.y;

        // Move horizontally (left/right) and vertically (forward/backward)
        Vector3 movement = new Vector3(horizontalInput, 0f, verticalInput);
        transform.Translate(movement * Time.deltaTime * cubeSpeed);

        // Smoothly change color based on horizontal movement
        // horizontalInput ranges from -1 (left) to +1 (right)
        // Convert it to 0 (red) to 1 (blue) for Color.Lerp
        float colorLerpValue = (horizontalInput + 1f) / 2f;
        material.color = Color.Lerp(Color.red, Color.blue, colorLerpValue);
    }
}
