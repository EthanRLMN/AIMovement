using Navigation;
using UnityEngine;


public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameObject TargetCursorPrefab = null;
    [SerializeField] private GameObject UnitPrefab = null;
    [SerializeField] private Transform PlayerStart = null;

    private GameObject targetCursor = null;
    private Unit unit = null;

    
    private void Start()
    {
        if (UnitPrefab)
        {
            GameObject unitInst = Instantiate(UnitPrefab, PlayerStart, false);
            unitInst.transform.parent = null;
            unit = unitInst.GetComponent<Unit>();

            Ray ray = new Ray(unitInst.transform.position, Vector3.down);
            if (Physics.Raycast(ray, out RaycastHit raycastInfo, 10f, 1 << LayerMask.NameToLayer("Floor")))
                unitInst.transform.position = raycastInfo.point;

            unit.SetSelected(true);
        }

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
                unit.SetTargetPos(newPos);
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