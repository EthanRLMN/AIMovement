using System;
using UnityEngine;


public class EntitySpawner : MonoBehaviour
{
    [SerializeField] private GameObject unitPrefab = null;
    [SerializeField] private GameObject unitStart = null;
    [SerializeField] private int initialSpawnCount = 5;

    private AIDirector aiDirector = null;


    private void Awake()
    {
        aiDirector = FindFirstObjectByType<AIDirector>();
    }


    private void Start()
    {
        SpawnEntities(initialSpawnCount);
    }

    
    
    private void SpawnEntities(int count)
    {
        if (!unitPrefab || !unitStart)
            return;
        
        for (int i = 0; i < count; ++i)
        {
            GameObject unitInstance = Instantiate(unitPrefab, unitStart.transform.position, unitStart.transform.rotation);
            Unit unit = unitInstance.GetComponent<Unit>();
            
            Ray ray = new Ray(unitInstance.transform.position, Vector3.down);
            if (Physics.Raycast(ray, out RaycastHit raycastInfo, 10f, 1 << LayerMask.NameToLayer("Floor")))
                unitInstance.transform.position = raycastInfo.point;

            unit.SetSelected(true);
            aiDirector?.RegisterAIUnit(unit);
        }
    }
}