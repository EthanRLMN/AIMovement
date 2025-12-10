using System.Collections.Generic;
using UnityEngine;


public class AIDirector : MonoBehaviour
{
    #region  Variables

    [SerializeField] private GameObject formationPrefab = null;
    public List<GameObject> aiUnits = new List<GameObject>();
    public GameObject LeadUnit { get; private set; } = null;
    private GameObject formationInstance = null;
    
    private static AIDirector instance = null;
    public static AIDirector Instance => instance;

    #endregion


    
    #region Unity Functions

    private void Awake()
    {
        InitInstance();
    }


    private void Start()
    {
        SetupFormation();
    }

    #endregion
    
    

    #region Custom Functions

    
    private void InitInstance()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        
        instance = this;
        DontDestroyOnLoad(this);
    }

    
    private void SetupFormation()
    {
        if (formationPrefab == null)
            return;
        
        formationInstance = Instantiate(formationPrefab, Vector3.zero, Quaternion.identity);
        LeadUnit = formationInstance.transform.GetChild(0).gameObject;
        
        // Register all units in the formation except the lead unit
        for (int i = 1; i < formationInstance.transform.childCount; ++i)
        {
            GameObject unitObj = formationInstance.transform.GetChild(i).gameObject;
            Unit unit = unitObj.GetComponent<Unit>();
            
            if (unit)
                RegisterAIUnit(unit);
        }
    }
    
    
    public void RegisterAIUnit(Unit unit)
    {
        if (!unit)
            return;
        
        if (!aiUnits.Contains(unit.gameObject))
            aiUnits.Add(unit.gameObject);
    }
    
    
    public void UnregisterAIUnit(Unit unit)
    {
        if (!unit)
            return;
        
        aiUnits.Remove(unit.gameObject);
        DestroyUnit(unit);
    }
    
    
    public void ClearAllUnits()
    {
        foreach (GameObject unit in aiUnits)
            if (unit)
                Destroy(unit.gameObject);
        
        aiUnits.Clear();
    }
    
    
    public void SendToPosition(Vector3 position)
    {
        LeadUnit.TryGetComponent(out Unit leadUnit);
        leadUnit.SetTargetPos(position);
        
        for (int i = 1; i < aiUnits.Count; ++i)
        {
            GameObject unit = aiUnits[i];
            
            if (!unit)
                continue;
            
            unit.TryGetComponent(out Unit u);
            u.SetTargetPos(position);
        }
    }
    
    
    public List<GameObject> GetAIUnits()
    {
        return aiUnits;
    }


    private void DestroyUnit(Unit unit)
    {
        if (unit)
            Destroy(unit.gameObject);
    }
    
    
    #endregion
}