using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class LevelSelectMenu : MonoBehaviour
{
    public InputAction moveAction;

    private float basePos;
    [SerializeField] private float upperLimit = 0;
    [SerializeField] private float lowerLimit = 0;

    private void Update()
    {
        float move = moveAction.ReadValue<float>();
        if (move > 0 && transform.position.y > basePos + upperLimit) { return; }
        if (move < 0 && transform.position.y < basePos + lowerLimit) { return; }
        transform.position += new Vector3(0, move * 4, 0);
    }

    private void Start()
    {
        basePos = transform.parent.transform.position.y;
        Debug.Log(basePos);
    }

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }
}