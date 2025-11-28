using Navigation;
using UnityEngine;


public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameObject TargetCursorPrefab = null;
    
    private GameObject targetCursor = null;
    private AIDirector aiDirector = null;


    private void Awake()
    {
        aiDirector = FindFirstObjectByType<AIDirector>();
    }


    private void Start()
    {
        OnMouseClicked += () =>
        {
            int floorLayer = 1 << LayerMask.NameToLayer("Floor");
            Ray ray = Camera.main!.ScreenPointToRay(Input.mousePosition);
            
            // unit move target
            if (!Physics.Raycast(ray, out RaycastHit raycastInfo, Mathf.Infinity, floorLayer))
                return;
            
            Vector3 newPos = raycastInfo.point;
            Vector3 targetPos = newPos;
            targetPos.y += 0.1f;
            GetTargetCursor().transform.position = targetPos;

            if (TileNavGraph.Instance.IsPosValid(newPos))
                if (aiDirector)
                    aiDirector.SendToPosition(newPos);
        };
    }

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
            OnMouseClicked?.Invoke();
    }

    private event InputEventHandler OnMouseClicked;


    private GameObject GetTargetCursor()
    {
        if (!targetCursor)
            targetCursor = Instantiate(TargetCursorPrefab);
        
        return targetCursor;
    }

    private delegate void InputEventHandler();
}