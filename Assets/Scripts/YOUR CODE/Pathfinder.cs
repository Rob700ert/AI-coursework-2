using System.Collections.Generic;
using UnityEngine;
using System.Diagnostics;
// Handles pathfinding, calculates routes and gives paths to ally agents
public class Pathfinder : PathfinderBase
{

    [SerializeField] private Transform gridTransform;
    [SerializeField] private float gridWidthInWorld = 100f;
    [SerializeField] private float gridHeightInWorld = 100f;
    private int requestPathCalls = 0;
    private float timer = 0f;

    public bool TakeCommand = false;

    // Finds the grid in the scene and take command is set to false on start 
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
        TakeCommand = false;
    }

    // Returns a movement cost depending on the type of terrain so the agent knows that some terrain is more costly to traverse through than others which will factor in to them deciding where to go
    private int GetterrainCost(int x, int y)
    {
        Map.Terrain terrain = GameData.Instance.Map.GetTerrainAt(x, y);

        switch (terrain)
        {
            case Map.Terrain.Grass:
                return 1;

            case Map.Terrain.Mud:
                return 2;

            case Map.Terrain.Water:
                return 4;

            default:
                return 1;


        }
    }

    // takes a calculated node path and turn it into world positions and gives it to the ally so they can follow it
    public void GivePathToAlly(SteeringAgent ally, List<Node> path)
    {
        if (ally == null || ally.Health <= 0 || path == null)
            return;



        List<Vector3> worldPath = new List<Vector3>();

        foreach (Node node in path)
        {
            // Converts each node's grid position into a position in the games map so it can be used
            Vector3 localPosition = new Vector3((node.x + 0.5f) * gridWidthInWorld / NodesWidth, (node.y + 0.5f) * gridHeightInWorld / NodesHeight, 0);

            Vector3 worldPosition = gridTransform.TransformPoint(localPosition);

            worldPath.Add(worldPosition);
        }

        // Gets the ally's pathfinding behaviour and gives it the new path for it to follow
        PathFindingBehaviour follower = ally.GetComponent<PathFindingBehaviour>();

        if (follower != null)
        {
            follower.SetPath(worldPath);
        }

    }

    // Calculates a path from the ally's current position to a chosen destination
    public bool RequestPath(SteeringAgent ally, Vector3 destination)
    {
        if (ally == null || gridTransform == null)
            return false;
        requestPathCalls++;
        // Finds the nearest navigatable starting and destination nodes to use later
        Node startNode = GetNearestNavigatableNode(GetNodeFromWorldPosition(ally.transform.position));

        Node endNode = GetNearestNavigatableNode(GetNodeFromWorldPosition(destination));

        if (startNode == null || endNode == null)
            return false;

        // Resets the grid before running the pathfinding algorithm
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

        // Gives the calculated path to the ally
        GivePathToAlly(ally, path);
        return true;
    }

    // executes the A* algorithm 
    public void ExecuteAlgorithm(Vector3 allyPosition, int destinationX, int destinationY)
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

    // Uses the A* algorithm to find the shortest route between two nodes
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

        // sets the starting node's initial path costs
        startNode.gc = 0;
        startNode.hc = EuclideanDistanceHeuristic(startNode.x, startNode.y, endNode.x, endNode.y);
        startNode.fc = startNode.gc + startNode.hc;

        openList.Add(startNode);
        startNode.onOpenList = true;

        // Continues searching for a path unless there is none
        while (openList.Count > 0)
        {
            // Sorts the nodes by their total cost and selects the cheapest one
            openList.Sort();

            Node currentNode = openList[0];

            openList.RemoveAt(0);
            currentNode.onOpenList = false;
            currentNode.onCloseList = true;

            // Checks whether the agent has reached the destination 
            if (currentNode == endNode)
            {
                List<Node> path = GetFoundPath(endNode);
                return path;
            }

            // Gets the nodes of the neighbours that are connected to the current node
            Node[] neighbours = currentNode.neighbour;

            for (int i = 0; i < neighbours.Length; i++)
            {
                Node currentNeighbour = neighbours[i];

                // Gets the movement cost of the neighbour's terrain
                int terraincost = GetterrainCost(currentNeighbour.x, currentNeighbour.y);

                // Skips neighbours that cannot be used or have already been checked
                if (currentNeighbour == null || currentNeighbour.onCloseList)
                    continue;

                // Calculates the cost of reaching the neighbour through the current node
                int newGCost = currentNode.gc + currentNode.neighbourCost[i] * terraincost;

                // Updates the neighbour if a better route has been found
                if (!currentNeighbour.onOpenList || newGCost < currentNeighbour.gc)
                {
                    currentNeighbour.parent = currentNode;
                    currentNeighbour.gc = newGCost;

                    // Calculates the estimated distance to the destination
                    currentNeighbour.hc = EuclideanDistanceHeuristic(currentNeighbour.x, currentNeighbour.y, endNode.x, endNode.y);

                    // Calculates the total cost of the agent  reaching the current neighbour
                    currentNeighbour.fc = currentNeighbour.gc + currentNeighbour.hc;

                    // Adds the neighbour to the list if it wasn't there before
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

    // Finds the nearest navigatable node incase the current one is un-naviagatable
    private Node GetNearestNavigatableNode(Node startNode)
    {
        if (startNode == null)
            return null;

        if (IsNodeNavigatable(startNode.x, startNode.y))
            return startNode;

        // Searches nearby nodes and everytime it finds a un-navigatable node it increase the radius of the search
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

    // gets a world position and turn it into x & y coordinates for the pathfinder to use
    public Node GetNodeFromWorldPosition(Vector3 worldPosition)
    {
        Vector3 localPosition = gridTransform.InverseTransformPoint(worldPosition);

        int x = Mathf.FloorToInt(localPosition.x / gridWidthInWorld * NodesWidth);

        int y = Mathf.FloorToInt(localPosition.y / gridHeightInWorld * NodesHeight);

        if (x < 0 || x >= NodesWidth || y < 0 || y >= NodesHeight)
            return null;

        return nodes[x + (NodesWidth * y)];
    }

    // Gets the position from where the player clicked for the agent to go to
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

        // turns the mouse-click position into grid coordinates for pathfinder to use
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector3 localPosition = gridTransform.InverseTransformPoint(mousePosition);

        int destinationX = Mathf.FloorToInt(localPosition.x / gridWidthInWorld * NodesWidth);

        int destinationY = Mathf.FloorToInt(localPosition.y / gridHeightInWorld * NodesHeight);

        if (destinationX < 0 || destinationX >= NodesWidth || destinationY < 0 || destinationY >= NodesHeight)
        {

            return;
        }

        // Calculates an individual path for each living ally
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

            // Finds the route and gives it to the ally agent
            List<Node> path = AStar(startNode, endNode);

            GivePathToAlly(ally, path);
        }




    }

    // calculates the distance between the two nodes for the A* algorithm to use
    private int EuclideanDistanceHeuristic(int currentx, int currenty, int targetx, int targety)
    {
        int distancex = (targetx - currentx) * movementXCost;
        int distancey = (targety - currenty) * movementYCost;

        return Mathf.RoundToInt(Mathf.Sqrt(distancex * distancex + distancey * distancey));
    }

    // Checks what for player input to turn take command true so the player can choose whether the ai pathfinding can be controlled or automatic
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

     
        timer += Time.deltaTime;

        if (timer >= 60f)
        {
            UnityEngine.Debug.Log("RequestPath called " + requestPathCalls + " times in one minute");

            requestPathCalls = 0;
            timer = 0f;
        }
   

        // Allows the to choose where the agents will pathfind to when the player uses mouse-click
        if (Input.GetMouseButtonDown(0) && TakeCommand == true)
        {
            SetDestination();
        }
    }
}
