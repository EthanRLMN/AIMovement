using System.Collections.Generic;
using Navigation;
using UnityEngine;


public class NodeRecord
{
    public Node Node; // Current Node
    public Connection Connection; // from this node to neighbour node
    public float CostSoFar; // sum of node cost to reach the node
    public float HeuristicCost; // estimated total cost
}


public class AIDirector : MonoBehaviour
{
    #region  Variables

    public List<GameObject> aiUnits = new List<GameObject>();
    public GameObject LeadUnit { get; set; } = null;
    
    private static AIDirector instance = null;
    public static AIDirector Instance => instance;

    private Node startNode = null;
    private Node goalNode = null;

    private List <NodeRecord> OpenList = new List<NodeRecord>();
    private List <NodeRecord> ClosedList = new List<NodeRecord>();

    #endregion


    
    #region Unity Functions

    private void Awake()
    {
        InitInstance();
    }

    #endregion
    
    

    #region Custom Functions


    private void InitFirstNode()
    {
        TileNavGraph navGraph = TileNavGraph.Instance;
        startNode = navGraph.GetNode(LeadUnit.transform.position);
        goalNode = navGraph.GetNode(LeadUnit.GetComponent<Movement>().TargetPos);
        
        NodeRecord startRecord = new NodeRecord
        {
            Node = startNode,
            Connection = null,
            CostSoFar = 0,
            HeuristicCost = ComputeHeuristic(startNode, goalNode)
        };
        
        OpenList.Add(startRecord);
    }


    private void ComputeNodes()
    {
        TileNavGraph navGraph = TileNavGraph.Instance;
        NodeRecord currentNode = null;
     
        InitFirstNode();
        
        while (OpenList.Count > 0)
        {
            OpenList.Sort((a, b) => (a.CostSoFar + a.HeuristicCost).CompareTo(b.CostSoFar + b.HeuristicCost));
            currentNode = OpenList[0];
            OpenList.Remove(currentNode);

            if (currentNode.Node == goalNode)
                break;
            
            foreach (Node neighbour in navGraph.GetNeighbourNodes(currentNode.Node))
            {
                if (ClosedList.Exists(nr => nr.Node == neighbour))
                    continue;

                float totalCost = currentNode.CostSoFar + neighbour.Weight;
                NodeRecord openNodeRecord = OpenList.Find(nr => nr.Node == neighbour);
                
                if (openNodeRecord != null)
                {
                    if (openNodeRecord.CostSoFar < totalCost)
                        continue;
                }
                else
                    openNodeRecord = new NodeRecord()
                    {
                        Node = neighbour
                    };
                
                openNodeRecord.CostSoFar = totalCost;
                openNodeRecord.HeuristicCost = ComputeHeuristic(openNodeRecord.Node, goalNode);
                openNodeRecord.Connection = new Connection() {FromNode = currentNode.Node};
                OpenList.Add(openNodeRecord);
            }
            
            ClosedList.Add(currentNode);
        }

        while (currentNode != null && currentNode.Node != startNode)
        {
            Instantiate(GameObject.CreatePrimitive(PrimitiveType.Sphere), currentNode.Node.Position + Vector3.up * 0.5f, Quaternion.identity);
            currentNode = ClosedList.Find(nr => nr.Node == currentNode.Connection.FromNode);
        }
        
        OpenList.Clear();
        ClosedList.Clear();
    }


    private float ComputeHeuristic(Node startNode, Node goalNode)
    {
        return Mathf.Sqrt(((goalNode.Position.x - startNode.Position.x) * (goalNode.Position.x - startNode.Position.x)) + (goalNode.Position.y - startNode.Position.y) * (goalNode.Position.y - startNode.Position.y));
    }
    

    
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
        
        ComputeNodes();
        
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