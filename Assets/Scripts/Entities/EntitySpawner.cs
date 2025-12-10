using System.Collections.Generic;
using UnityEngine;


public class EntitySpawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> unitFormations = new List<GameObject>();
    [SerializeField] private GameObject unitToSpawn = null;
    [SerializeField] private GameObject unitStart = null;
    [SerializeField] private int initialSpawnCount = 5;
    


    private void Start()
    {
        SpawnEntities(initialSpawnCount);
    }
    
    
    private void SpawnEntities(int count)
    {
        GameObject unitPrefabToSpawn = unitFormations.Find(go => go == unitToSpawn);
        if (!unitPrefabToSpawn || !unitStart)
            return;
        
        for (int i = 0; i < count; ++i)
        {
            GameObject unitInstance = Instantiate(unitPrefabToSpawn, unitStart.transform.position, unitStart.transform.rotation);
            Unit unit = unitInstance.transform.GetChild(0).GetComponent<Unit>();
            
            Ray ray = new Ray(unitInstance.transform.position, Vector3.down);
            if (Physics.Raycast(ray, out RaycastHit raycastInfo, 10f, 1 << LayerMask.NameToLayer("Floor")))
                unitInstance.transform.position = raycastInfo.point;

            unit.SetSelected(true);
            AIDirector.Instance.RegisterAIUnit(unit);
        }
    }
}