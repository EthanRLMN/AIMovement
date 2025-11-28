using System.Collections.Generic;
using UnityEngine;


public class AIDirector : MonoBehaviour
{
    #region  Variables
    
    private List<Unit> aiUnits = new List<Unit>();
    [SerializeField] private float MaxSpeed = 10f; // Unit max speed
    [SerializeField] private float AngularSpeed = 180f; // Unit angular speed (degrees per second)

    #endregion
    
    
    
    #region Custom Functions
    
    
    public void RegisterAIUnit(Unit unit)
    {
        if (!unit)
            return;
        
        if (!aiUnits.Contains(unit))
            aiUnits.Add(unit);
    }
    
    
    public void UnregisterAIUnit(Unit unit)
    {
        if (!unit)
            return;
        
        aiUnits.Remove(unit);
        DestroyUnit(unit);
    }
    
    
    public void ClearAllUnits()
    {
        foreach (Unit unit in aiUnits)
            if (unit)
                Destroy(unit.gameObject);
        
        aiUnits.Clear();
    }
    
    
    public void SendToPosition(Vector3 position)
    {
        foreach (Unit unit in aiUnits)
            if (unit) 
                unit.SetTargetPos(position);
    }

    
    public void SendUnitToPosition(Unit unit, Vector3 position)
    {
        if (unit) 
            unit.SetTargetPos(position);
    }
    
    
    public List<Unit> GetAIUnits()
    {
        return aiUnits;
    }


    public Unit GetLeadUnit()
    {
        return aiUnits[0] != null ? aiUnits[0] : null;
    }


    public void DestroyUnit(Unit unit)
    {
        if (unit)
            Destroy(unit.gameObject);
    }
    
    
    #endregion
}