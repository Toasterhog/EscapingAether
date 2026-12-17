using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;


[Serializable]
public enum InterpolationMode
{
    Erp,
    AssumeZeroOrgLerp,
    Cubic,
    Squared,
    AnotherErp,
    Tan,
    Instant
}

[Serializable]
public struct LerpTrio
{
    [HideInInspector] public float val;
    [HideInInspector] public float _tgt;
    [HideInInspector] public float tgt { get => _tgt; set => _tgt = value * tgtMull; }
    public float tgtMull;
    public float spd;

    [SerializeField] public InterpolationMode interpolationMode;

    public float Do()
    {
        switch (interpolationMode)
        {
            case InterpolationMode.Erp:
                return Erp();
            case InterpolationMode.AssumeZeroOrgLerp:
                return AssumeZeroOrgLerp();
            case InterpolationMode.Cubic:
                return CubicInterpolation();
            case InterpolationMode.Squared:
                return SquaredInterpolation();
            case InterpolationMode.AnotherErp:
                return Ease();
            case InterpolationMode.Tan:
                return Tan();
            case InterpolationMode.Instant:
                return Instant();
            default: 
                return 0;
        }
    }
    public float Erp()
    {
        val = Mathf.Lerp(val, tgt, spd * Time.deltaTime);
        return val;
    }
    public float AssumeZeroOrgLerp()
    {
        val = Mathf.Lerp(0, tgt*tgtMull, val/tgt + spd * Time.deltaTime);
        return val;
    }

    public float CubicInterpolation()
    {
        float diff = tgt - val;
        float amount = Mathf.Clamp(spd * spd * diff*diff * Time.deltaTime, 0.05f, 1f);
        val += amount * diff;
        return val;
    }
    public float SquaredInterpolation()
    {
        const float callibrator = 1f;
        float diff = tgt - val;
        float amount = Mathf.Clamp(spd * callibrator * Mathf.Abs(diff) * Time.deltaTime, 0.05f, 1f);
        val += amount * diff;
        return val;
    }

    public float Ease() //tror detta är exakt samma som Erp
    {
        val = val * (1f - spd*Time.deltaTime) + tgt  * spd*Time.deltaTime;
        return val;
    }

    public float Tan()
    {
        const float callibrator = 4f;
        float s = spd * callibrator * Time.deltaTime;
        if (s < 0.001f) return val;
        val = Mathf.Atan((val - tgt) * s) / (s * 1.1f) + tgt;
        if (float.IsNaN(val))
        {
            val = 6767;
            Debug.LogError("Tan interp camera is dividing by zero");
        } 
        return val;
    }
    public float Instant()
    {
        val = tgt;
        return val;
    }

    
    public LerpTrio(float tm, float s)
    {
        val = 0;
        _tgt = 0;
        tgtMull = tm;
        spd = s;
        interpolationMode = InterpolationMode.Erp;
        tgt = 0;
    }
}
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform PlayerTransform;
    [SerializeField] private float VerticalConstantOffset = 3f;

    [SerializeField] private LerpTrio Hoffset = new LerpTrio(1, 1);
    [SerializeField] private LerpTrio Voffset = new LerpTrio(1, 1);
    [SerializeField] private LerpTrio Htail = new LerpTrio(1, 1);
    [SerializeField] private LerpTrio Vtail = new LerpTrio(1, 1);

    private Vector2 moveInput;
    private float playerFacingDirection;
    private Vector2 player => PlayerTransform.position;
    private Vector2 _camera {get => transform.position; set => transform.position = value;}
    
    private Vector2 topLeft;
    private Vector2 bottomRight;
    private Vector2 halfCameraSize;
    
    void FixedUpdate()
    {
        
        Hoffset.tgt = playerFacingDirection;
        Voffset.tgt = moveInput.y;
        Hoffset.Do();
        Voffset.Do();
        
        Htail.tgt = player.x + Hoffset.val;
        Vtail.tgt = player.y + Voffset.val;
        Htail.Do();
        Vtail.Do();
        //float idc = Htail.tgt < Htail.val ? Htail.Tan() : Htail.SquaredInterpolation();
        
        
        //_camera = new Vector3(Htail.val, Vtail.val, -10f);
        Vector2 result = new Vector2(Htail.val, Vtail.val + VerticalConstantOffset);
        result.x = Mathf.Clamp(result.x, topLeft.x + halfCameraSize.x, bottomRight.x - halfCameraSize.x);
        result.y = Mathf.Clamp(result.y, bottomRight.y + halfCameraSize.y, topLeft.y - halfCameraSize.y);
        transform.position = result;
    
    }
    // void FixedUpdate()
    // {
    //     Htail.tgt = player.x;
    //     Vtail.tgt = player.y;
    //     Htail.Do();
    //     Vtail.Do();
    //
    //     Hoffset._tgt = playerFacingDirection * Hoffset.tgtMull + Htail.val;
    //     Voffset._tgt = moveInput.y * Voffset.tgtMull + VerticalConstantOffset + Vtail.val;
    //     Vector2 clamped = ClampToBoundsVector(Hoffset._tgt, Voffset._tgt);
    //     Hoffset._tgt = clamped.x;
    //     Voffset._tgt = clamped.y;
    //     Hoffset.Do();
    //     Voffset.Do();
    //
    //     // Vector2 somevec = new Vector2(Htail.val + Hoffset.val, Vtail.val + Voffset.val + VerticalConstantOffset);
    //     // Vector2 clamped = ClampToBoundsVector(somevec.x, somevec.y);
    //     
    //     
    //     //float idc = Htail.tgt < Htail.val ? Htail.Tan() : Htail.SquaredInterpolation();
    //     
    //     
    //     //_camera = new Vector3(Htail.val, Vtail.val, -10f);
    //     // Vector2 result = new Vector2(Htail.val, Vtail.val + VerticalConstantOffset);
    //     // result.x = Mathf.Clamp(result.x, topLeft.x + halfCameraSize.x, bottomRight.x - halfCameraSize.x);
    //     // result.y = Mathf.Clamp(result.y, topLeft.y - halfCameraSize.y, bottomRight.y + halfCameraSize.y);
    //     Vector2 result = new Vector2( Hoffset.val, Voffset.val);
    //     transform.position = result;
    //
    // }

    // private void OnDrawGizmos()
    // {
    //     Gizmos.color = Color.yellow;
    //     Vector2 pos1 = new Vector2(Htail.val, Vtail.val + Mathf.Sin(Time.time));
    //     Gizmos.DrawSphere(pos1, 0.2f);
    //     
    //     Gizmos.color = Color.limeGreen;
    //     Vector2 pos2 = new Vector2(Hoffset.val, Voffset.val + Mathf.Sin(Time.time+2f));
    //     Gizmos.DrawSphere(pos2, 0.2f);
    // }

    private void ClampToBounds(ref float h, ref float v)
    {
        h = Mathf.Clamp(h, topLeft.x + halfCameraSize.x, bottomRight.x - halfCameraSize.x);
        v = Mathf.Clamp(v, bottomRight.y + halfCameraSize.y, topLeft.y - halfCameraSize.y);
    }
    private Vector2 ClampToBoundsVector(float h, float v)
    {
        Vector2 result = new Vector2(h,v);
        result.x = Mathf.Clamp(result.x, topLeft.x + halfCameraSize.x, bottomRight.x - halfCameraSize.x);
        result.y = Mathf.Clamp(result.y, bottomRight.y + halfCameraSize.y, topLeft.y - halfCameraSize.y); //HÄR KANske
        return result;
    }

    public void OnMoveInput(InputAction.CallbackContext inputContext)
    {
        moveInput = inputContext.ReadValue<Vector2>();
    }

    private void Start()
    {
        Camera cam = GetComponent<Camera>();
        if(PlayerTransform is null) PlayerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        PlayerCore pc = PlayerTransform.GetComponent<PlayerCore>();
        pc.SpriteFlipXAction += (dir) => { playerFacingDirection = dir; };
        cam.nearClipPlane = -10f;
        topLeft = GameObject.Find("TopLeftBoundry").transform.position;
        bottomRight = GameObject.Find("BottomRightBoundry").transform.position;
        float size = cam.orthographicSize;
        halfCameraSize = new Vector2(size * cam.aspect, size);
    }
}
