using System.Collections.Generic;
using UnityEngine;


public class AIDirector : MonoBehaviour
{
    #region  Variables

    public List<GameObject> aiUnits = new List<GameObject>();
    public GameObject LeadUnit { get; set; } = null;
    
    private static AIDirector instance = null;
    public static AIDirector Instance => instance;

    #endregion


    
    #region Unity Functions

    private void Awake()
    {
        InitInstance();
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
    
    
    public void RegisterAIUnit(Unit unit)
    {
        if (!unit)
            return;
        
        if (!aiUnits.Contains(unit.gameObject))
            aiUnits.Add(unit.gameObject);
        
        if (LeadUnit)
            unit.FormationOffset = unit.transform.position - LeadUnit.transform.position;
        
        unit.SetSelected(true);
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
        if (!LeadUnit)
            return;
        
        LeadUnit.TryGetComponent(out Unit leadUnit);
        leadUnit.SetTargetPos(position);
        
        Quaternion targetRotation = Quaternion.LookRotation((position - leadUnit.transform.position).normalized);
        
        for (int i = 1; i < aiUnits.Count; ++i)
        {
            GameObject unit = aiUnits[i];
            
            if (!unit)
                continue;
            
            unit.TryGetComponent(out Unit u);
            
            Vector3 rotatedOffset = targetRotation * u.FormationOffset;
            Vector3 target = position + rotatedOffset;
            u.SetTargetPos(target);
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