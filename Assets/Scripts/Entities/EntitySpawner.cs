using System.Collections.Generic;
using UnityEngine;


public class EntitySpawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> unitFormationPrefabs = new List<GameObject>();
    [SerializeField] private GameObject unitFormationToSpawn = null;
    [SerializeField] private GameObject unitStart = null;
    


    private void Start()
    {
        SpawnUnitFormation();
    }
    
    
    private void SpawnUnitFormation()
    {
        GameObject unitFormationPrefab = unitFormationPrefabs.Find(go => go == unitFormationToSpawn);
        if (!unitFormationPrefab || !unitStart)
            return;
        
        GameObject prefabInstance = Instantiate(unitFormationPrefab, unitStart.transform.position, unitStart.transform.rotation); // Instantiate the formation prefab at the start position
        for (int i = 0; i < unitFormationPrefab.transform.childCount; ++i) // Iterate through each unit in the formation
        {
            Unit unit = prefabInstance.transform.GetChild(i).GetComponent<Unit>(); // Get the Unit component of the child

            if (i == 0)
                AIDirector.Instance.LeadUnit = prefabInstance.transform.GetChild(0).gameObject; // Defines the first unit of the prefab as the Lead Unit
            
            AIDirector.Instance.RegisterAIUnit(unit); // Register the unit with the AIDirector (Required to send commands to the unit)
            
            Ray ray = new Ray(prefabInstance.transform.position, Vector3.down);
            if (Physics.Raycast(ray, out RaycastHit raycastInfo, 10f, 1 << LayerMask.NameToLayer("Floor")))
                prefabInstance.transform.position = raycastInfo.point; // Adjust the formation position to be on the floor

            unit.SetSelected(true); // Mark unit as selected (visual feedback)
        }
    }
}