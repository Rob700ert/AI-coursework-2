using System.Collections.Generic;
using UnityEngine;

public class Pathfinder : PathfinderBase
{
   
    [SerializeField] private Transform gridTransform;
    [SerializeField] private float gridWidthInWorld = 100f;
    [SerializeField] private float gridHeightInWorld = 100f;

    public bool TakeCommand = true;
    private void Start()
    {
        if (gridTransform == null)
        {
            GridRenderer grid = FindFirstObjectByType<GridRenderer>();

            if (grid != null)
            {
                gridTransform = grid.transform;
            }
            
        }
    }

   

    public void GivePathToAlly(SteeringAgent ally, List<Node> path)
    {
        if (ally == null || ally.Health <= 0 || path == null)
            return;

       

        List<Vector3> worldPath = new List<Vector3>();

        foreach (Node node in path)
        {
            Vector3 localPosition = new Vector3((node.x + 0.5f) * gridWidthInWorld / NodesWidth, (node.y + 0.5f) * gridHeightInWorld / NodesHeight, 0);

            Vector3 worldPosition = gridTransform.TransformPoint(localPosition);

            worldPath.Add(worldPosition);
        }

        PathFindingBehaviour follower = ally.GetComponent<PathFindingBehaviour>();

        if (follower != null)
        {
            follower.SetPath(worldPath);
        }
       
    }

    public bool RequestPath(SteeringAgent ally, Vector3 destination)
    {
        if (ally == null || gridTransform == null)
            return false;

        // Find the ally's starting node
        Node startNode = GetNearestNavigatableNode(GetNodeFromWorldPosition(ally.transform.position));

        // Find the destination node
        Node endNode = GetNearestNavigatableNode(GetNodeFromWorldPosition(destination));

        if (startNode == null || endNode == null)
            return false;

        // Reset the grid before running A*
        foreach (Node node in nodes)
        {
            node.Reset();
        }

        List<Node> path = AStar(startNode, endNode);

        if (path == null)
        {
            GivePathToAlly(ally, new List<Node>());
            return false;
        }

        GivePathToAlly(ally, path);
        return true;
    }

    public void ExecuteAlgorithm(Vector3 allyPosition,int destinationX, int destinationY)
    {
        foreach (var node in nodes)
        {
            node.Reset();
        }

        Node startNode = GetNodeFromWorldPosition(allyPosition);

        Node endNode = nodes[destinationX + (NodesWidth * destinationY)];

        if (startNode == null || endNode == null)
            return;

        AStar(startNode, endNode);
    }

    public List<Node> AStar(Node startNode, Node endNode)
    {
        if (startNode == null || endNode == null)
        {
       
            return null;
        }

        if (startNode == endNode)
        {
            startNode.onCloseList = true;
            List<Node> singleNodePath = new List<Node>() { startNode };
           
            return singleNodePath;
        }

        List<Node> openList = new List<Node>();

        startNode.gc = 0;
        startNode.hc = EuclideanDistanceHeuristic(startNode.x, startNode.y, endNode.x, endNode.y);
        startNode.fc = startNode.gc + startNode.hc;

        openList.Add(startNode);
        startNode.onOpenList = true;

        while (openList.Count > 0)
        {
            openList.Sort();

            Node currentNode = openList[0];

            openList.RemoveAt(0);
            currentNode.onOpenList = false;
            currentNode.onCloseList = true;

            if (currentNode == endNode)
            {
                List<Node> path = GetFoundPath(endNode);
                return path;
            }

            Node[] neighbours = currentNode.neighbour;

            for (int i = 0; i < neighbours.Length; i++)
            {
                Node currentNeighbour = neighbours[i];

                if (currentNeighbour == null || currentNeighbour.onCloseList)
                    continue;

                int newGCost = currentNode.gc + currentNode.neighbourCost[i];

                if (!currentNeighbour.onOpenList || newGCost < currentNeighbour.gc)
                {
                    currentNeighbour.parent = currentNode;
                    currentNeighbour.gc = newGCost;

                    currentNeighbour.hc = EuclideanDistanceHeuristic(currentNeighbour.x, currentNeighbour.y, endNode.x, endNode.y);

                    currentNeighbour.fc = currentNeighbour.gc + currentNeighbour.hc;

                    if (!currentNeighbour.onOpenList)
                    {
                        openList.Add(currentNeighbour);
                        currentNeighbour.onOpenList = true;
                    }
                }
            }
        }

      

        return null;
    }

    private Node GetNearestNavigatableNode(Node startNode)
    {
        if (startNode == null)
            return null;

        if (IsNodeNavigatable(startNode.x, startNode.y))
            return startNode;

        for (int radius = 1; radius <= 5; radius++)
        {
            for (int y = startNode.y - radius; y <= startNode.y + radius; y++)
            {
                for (int x = startNode.x - radius; x <= startNode.x + radius; x++)
                {
                    if (x < 0 || x >= NodesWidth || y < 0 || y >= NodesHeight)
                        continue;

                    if (IsNodeNavigatable(x, y)) return nodes[x + (NodesWidth * y)];
                }
            }
        }

        return null;
    }

    public Node GetNodeFromWorldPosition(Vector3 worldPosition)
    {
        Vector3 localPosition =gridTransform.InverseTransformPoint(worldPosition);

        int x = Mathf.FloorToInt(localPosition.x / gridWidthInWorld * NodesWidth);

        int y = Mathf.FloorToInt(localPosition.y / gridHeightInWorld * NodesHeight);

        if (x < 0 || x >= NodesWidth || y < 0 || y >= NodesHeight)
            return null;

        return nodes[x + (NodesWidth * y)];
    }
    private void SetDestination()
    {
        if (gridTransform == null)
        {
            return;
        }

        if (Camera.main == null)
        {
            return;
        }

       
       Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition );

       Vector3 localPosition = gridTransform.InverseTransformPoint(mousePosition);

        int destinationX = Mathf.FloorToInt(localPosition.x / gridWidthInWorld * NodesWidth);

        int destinationY = Mathf.FloorToInt(localPosition.y / gridHeightInWorld * NodesHeight);

        if (destinationX < 0 || destinationX >= NodesWidth || destinationY < 0 || destinationY >= NodesHeight)
        {
          
            return;
        }

        

        foreach (SteeringAgent ally in GameData.Instance.allies)
        {
            if (ally == null || ally.Health <= 0)
                continue;

            Node startNode = GetNearestNavigatableNode(GetNodeFromWorldPosition(ally.transform.position)
 );
            Node endNode = nodes[destinationX + (NodesWidth * destinationY)];

            if (startNode == null)
            {
                continue;
            }

           

            if (startNode == null || endNode == null)
                continue;

            foreach (Node node in nodes)
                node.Reset();

            List<Node> path = AStar(startNode, endNode);

            GivePathToAlly(ally, path);
        }
       
        

         
    }
    private int EuclideanDistanceHeuristic(int currentx, int currenty,int targetx,int targety)
    {
        int distancex = (targetx - currentx) * movementXCost;
        int distancey = (targety - currenty) * movementYCost;

        return Mathf.RoundToInt(Mathf.Sqrt(distancex * distancex + distancey * distancey)
        );
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            TakeCommand = true;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            TakeCommand = false;
        }

     //    Debug.Log("take command in pathfinder is  " + TakeCommand);
        if (Input.GetMouseButtonDown(0) && TakeCommand == true)
        {
            SetDestination();
        }
    }
}
