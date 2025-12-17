using System.Collections.Generic;
using System.Linq;
using Navigation;
using UnityEngine;
using UnityEngine.SceneManagement;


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

    private List<NodeRecord> OpenList = new List<NodeRecord>();
    private List<NodeRecord> ClosedList = new List<NodeRecord>();
    private List<GameObject> pathPoints = new List<GameObject>();

    [SerializeField] private bool usePathfindingInThisScene = true;

    #endregion


    #region Unity Functions

    private void Awake()
    {
        InitInstance();

        Scene activeScene = SceneManager.GetActiveScene();
        if (activeScene.buildIndex == 0)
            usePathfindingInThisScene = false;
        else if (activeScene.buildIndex == 1)
            usePathfindingInThisScene = true;
    }

    #endregion
    
    

    #region Custom Functions

    private void ClearPathPoints()
    {
        if (pathPoints == null)
            return;

        foreach (GameObject point in pathPoints)
        {
            if (point)
                Destroy(point);
        }

        pathPoints.Clear();
    }


    private void InitFirstNode()
    {
        ClosedList.Clear();
        
        TileNavGraph navGraph = TileNavGraph.Instance;
        startNode = navGraph.GetNode(LeadUnit.transform.position);
        goalNode = navGraph.GetNode(LeadUnit.GetComponent<Movement>().TargetPos);

        if (startNode == null || goalNode == null)
        {
            Debug.LogWarning("Start or goal node is null.");
            return;
        }
        
        OpenList.Clear();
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
        if (!usePathfindingInThisScene)
            return;

        ClearPathPoints();

        TileNavGraph navGraph = TileNavGraph.Instance;
        NodeRecord currentNode = null;
     
        InitFirstNode();

        if (startNode == null || goalNode == null)
            return;

        bool goalReached = false;
        
        while (OpenList.Count > 0)
        {
            OpenList.Sort((NodeRecord a, NodeRecord b) =>
            {
                float fa = a.CostSoFar + a.HeuristicCost;
                float fb = b.CostSoFar + b.HeuristicCost;
                return fa.CompareTo(fb);
            });

            currentNode = OpenList[0];
            OpenList.Remove(currentNode);

            if (currentNode.Node == goalNode)
            {
                goalReached = true;
                break;
            }
            
            foreach (Node neighbour in navGraph.GetNeighbourNodes(currentNode.Node))
            {
                if (neighbour == null)
                    continue;
                
                if (ClosedList.Exists((NodeRecord nr) => nr.Node == neighbour))
                    continue;

                int connectionCost = navGraph.GetConnectionsGraph[currentNode.Node].First((Connection c) => c.ToNode == neighbour).Cost;
                float totalCost = currentNode.CostSoFar + connectionCost;

                NodeRecord openNodeRecord = OpenList.Find((NodeRecord nr) => nr.Node == neighbour);
                
                if (openNodeRecord != null)
                {
                    if (openNodeRecord.CostSoFar <= totalCost)
                        continue;
                }
                else
                {
                    openNodeRecord = new NodeRecord
                    {
                        Node = neighbour
                    };

                    OpenList.Add(openNodeRecord);
                }
                
                openNodeRecord.CostSoFar = totalCost;
                openNodeRecord.HeuristicCost = ComputeHeuristic(openNodeRecord.Node, goalNode);
                openNodeRecord.Connection = new Connection
                {
                    FromNode = currentNode.Node,
                    ToNode = neighbour
                };
            }
            
            ClosedList.Add(currentNode);
        }

        if (!goalReached)
        {
            Debug.LogWarning("A* failed: no path found between start and goal.");
            OpenList.Clear();
            ClosedList.Clear();
            return;
        }

        List<Vector3> reconstructedPath = new List<Vector3>();
        
        while (currentNode.Node != startNode)
        {
            Vector3 worldPos = currentNode.Node.Position + Vector3.up * 0.5f;
            
            reconstructedPath.Add(worldPos);
            
            GameObject point = Instantiate(GameObject.CreatePrimitive(PrimitiveType.Sphere), worldPos, Quaternion.identity);
            pathPoints.Add(point);
            
            if (currentNode.Connection == null || currentNode.Connection.FromNode == null)
                break;

            Node fromNode = currentNode.Connection.FromNode;
            currentNode = ClosedList.Find((NodeRecord nr) => nr.Node == fromNode);

            if (currentNode == null)
                break;
        }
        
        reconstructedPath.Reverse();

        if (LeadUnit && LeadUnit.TryGetComponent(out Movement movement))
        {
            movement.SetPath(new List<Vector3>(reconstructedPath));
        }
        
        OpenList.Clear();
        ClosedList.Clear();
    }


    private float ComputeHeuristic(Node start, Node end)
    {
        if (start == null || end == null)
            return 0f;

        float dx = end.Position.x - start.Position.x;
        float dz = end.Position.z - start.Position.z;
        return Mathf.Sqrt(dx * dx + dz * dz);
    }
    

    
    private void InitInstance()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        
        instance = this;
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

        if (usePathfindingInThisScene)
        {
            leadUnit.SetTargetPos(position);
            
            ComputeNodes();
        }
        else
        {
            leadUnit.SetTargetPos(position);
        }
        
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
