using System.Collections.Generic;
using UnityEngine;

public class Pathfinder : PathfinderBase
{
    private const int StartNodeX = 60;
    private const int StartNodeY = 69;
    private const int EndNodeX = 50;
    private const int EndNodeY = 70;
    [SerializeField] private Transform gridTransform;
    [SerializeField] private float gridWidthInWorld = 100f;
    [SerializeField] private float gridHeightInWorld = 100f;
    private void Start()
    {
        if (gridTransform == null)
        {
            GridRenderer grid = FindFirstObjectByType<GridRenderer>();

            if (grid != null)
            {
                gridTransform = grid.transform;
            }
            else
            {
                Debug.LogError("Could not find GridRenderer!");
            }
        }
    }

    public void ExecuteAlgorithm(int destinationX, int destinationY)
    {
        foreach (var node in nodes)
        {
            node.Reset();
        }

        Node startNode = nodes[StartNodeX + (NodesWidth * StartNodeY)];

        Node endNode = nodes[destinationX + (NodesWidth * destinationY)];

        List<Node> path = AStar(startNode, endNode);
    }

    public List<Node> AStar(Node startNode, Node endNode)
    {
        if (startNode == endNode)
        {
            startNode.onCloseList = true;
            return new List<Node>() { startNode };
        }

        List<Node> openList = new List<Node>(nodes.Length);

        openList.Add(startNode);
        Node currentNode;

        while (openList.Count > 0)
        {
            openList.Sort();
            currentNode = openList[0];
            openList.RemoveAt(0);
            currentNode.onCloseList = true;

            currentNode.onCloseList = true;

            if (currentNode == endNode)
            {
                return GetFoundPath(endNode);
            }

            Node[] neighbours = currentNode.neighbour;
            int neighbourcount = neighbours.Length;
            for (int connectedNodesIndex = 0; connectedNodesIndex < neighbourcount; ++connectedNodesIndex)
            {
                Node currentNeighbour = neighbours[connectedNodesIndex];

                if (currentNeighbour.onCloseList)
                {
                    continue;
                }

                int gcost = currentNode.gc +
             currentNode.neighbourCost[connectedNodesIndex];

                if (!currentNeighbour.onOpenList || gcost < currentNeighbour.gc)
                {
                    currentNeighbour.parent = currentNode;

                    currentNeighbour.gc = gcost;

                    currentNeighbour.hc = EuclideanDistanceHeuristic(
                        currentNeighbour.x,
                        currentNeighbour.y,
                        endNode.x,
                        endNode.y
                    );

                    currentNeighbour.fc = currentNeighbour.gc + currentNeighbour.hc;

                    if (!currentNeighbour.onOpenList)
                    {
                        openList.Add(currentNeighbour);
                        currentNeighbour.onOpenList = true;
                    }
                }

               
            }

        }


        return GetFoundPath(null);
    }

    private void SetDestination()
    {
        if (gridTransform == null)
        {
            Debug.LogError("GridTransform is still NULL!");
            return;
        }

        if (Camera.main == null)
        {
            Debug.LogError("Main Camera is NULL!");
            return;
        }

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(
            Input.mousePosition
        );

        Vector3 localPosition = gridTransform.InverseTransformPoint(mousePosition);

        Debug.Log("Local position: " + localPosition);

        int destinationX = Mathf.FloorToInt(
            localPosition.x / gridWidthInWorld * NodesWidth
        );

        int destinationY = Mathf.FloorToInt(
            localPosition.y / gridHeightInWorld * NodesHeight
        );

        if (destinationX < 0 || destinationX >= NodesWidth ||
            destinationY < 0 || destinationY >= NodesHeight)
        {
            Debug.Log("Clicked outside the map");
            return;
        }

        Debug.Log("Destination: " + destinationX + ", " + destinationY);

        ExecuteAlgorithm(destinationX, destinationY);
    }
    private int EuclideanDistanceHeuristic(int currentx, int currenty, int targetx, int targety)
    {
        int distancex = (targetx - currentx) * movementXCost;
        int distancey = (targety - currenty) * movementYCost;
        return (int)Mathf.Sqrt((float)((distancex + (distancex) + distancey * distancey)));
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            SetDestination();
        }
    }
}
