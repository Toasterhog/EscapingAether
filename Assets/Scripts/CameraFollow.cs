using System;
using UnityEngine;
using UnityEngine.InputSystem;

// public struct LerpTrio
// {
//     public float val;
//     public float tgt;
//     public float spd;
//
//     public float Erp()
//     {
//         val = Mathf.Lerp(val, tgt, spd);
//         return val;
//     }
//     public float AssumeZeroOrgLerp()
//     {
//         val = Mathf.Lerp(0, tgt, spd + val/tgt);
//         return val;
//     }
// }
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform PlayerTransform;
    [SerializeField] private float tailSpeed = 0.8f;
    [SerializeField] private float HoffsettAmount = 1f;
    [SerializeField] private float VoffsettAmount = 1f;
    [SerializeField] private float HoffsettSpeed = 2.8f; // H / V separation not implemented
    [SerializeField] private float VoffsettSpeed = 2.8f;
    
    private Vector2 offsett;
    private Vector2 offsettTarget;
    private Vector2 moveInput;
    private float playerFacingDirection;
    private Vector2 tail;
    private Vector2 player => PlayerTransform.position;
    private Vector2 _camera {get => transform.position; set => transform.position = value;}
    
    void Update()
    {
        offsettTarget = new Vector2(HoffsettAmount * playerFacingDirection, VoffsettAmount * moveInput.y);
        offsett = Vector2.Lerp(offsett, offsettTarget, HoffsettSpeed * Time.deltaTime);
        
        Vector2 move = player + offsett - tail;
        float amount = Mathf.Min(tailSpeed * move.sqrMagnitude * Time.deltaTime, 1.0f);
        tail += amount * move;

        
        Vector2 result = tail ;
        _camera = new Vector3(result.x, result.y, -10f);
    }

    public void OnMoveInput(InputAction.CallbackContext inputContext)
    {
        moveInput = inputContext.ReadValue<Vector2>();
    }

    private void Start()
    {
        PlayerCore pc = PlayerTransform.GetComponent<PlayerCore>();
        pc.SpriteFlipXAction += (dir) => { playerFacingDirection = dir; };
    }
}
