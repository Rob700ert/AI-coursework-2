using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
public class PathfinderBase : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    protected const int NodesWidth = Map.MapWidth;
    protected const int NodesHeight = Map.MapHeight;

    private Map map;

    

    

    [SerializeField]
    protected int movementXCost = 10;

    [SerializeField]
    protected int movementYCost = 10;

    [SerializeField]
    protected int movementDiagonalCost = 14;

    protected int movementDiagonalMinusXY;

    protected Node[] nodes;


    // make sure the map reference, calculated cost, nodes and their connections are setup for the script to use 
    protected void Awake()
    {

        map = GameData.Instance.Map;
       
        movementDiagonalMinusXY = movementDiagonalCost - (movementXCost + movementYCost);
        CreateNodes();
        CreateNodeConnections();
    }


    protected bool IsNodeNavigatable(int x, int y)
    {
        return map != null && x >= 0 && x < NodesWidth && y >= 0 && y < NodesHeight && map.IsNavigatable(x, y);
    }

    //creates nodes for the script to use
    private void CreateNodes()
    {
        nodes = new Node[NodesWidth * NodesHeight];
        for (int y = 0; y < NodesHeight; y++)
        {
            for (int x = 0; x < NodesWidth; x++)
            {
                Node Node = new Node();
                Node.x = x; Node.y = y;
                nodes[x + (NodesWidth * y)] = Node;
            }
        }

    }

    //creates the connections between the nodes 
    private void CreateNodeConnections()
    {
        for (int nodeY = 0; nodeY < NodesHeight; nodeY++)
        {
            for (int nodeX = 0; nodeX < NodesWidth; nodeX++)
            {
                int nodeIndex = nodeX + (NodesWidth * nodeY);

                Node node = nodes[nodeIndex];

                if (!map.IsNavigatable(nodeX, nodeY))
                {
                    node.neighbour = new Node[0];
                    node.neighbourCost = new int[0];
                    continue;
                }

                int connectedNodesCount = 0;

                // Count connections to the current node
                for (int neighbourY = nodeY - 1; neighbourY <= nodeY + 1; neighbourY++)
                {
                    for (int neighbourX = nodeX - 1; neighbourX <= nodeX + 1; neighbourX++)
                    {
                        if (neighbourX < 0 || neighbourX >= NodesWidth ||neighbourY < 0 || neighbourY >= NodesHeight || (neighbourX == nodeX && neighbourY == nodeY))
                        {
                            continue;
                        }

                        if (!map.IsNavigatable(neighbourX, neighbourY))
                        {
                            continue;
                        }

                        connectedNodesCount++;
                    }
                }

                node.neighbour = new Node[connectedNodesCount];
                node.neighbourCost = new int[connectedNodesCount];

                int connectedNodesIndex = 0;

                // Populate neighbour arrays
                for (int neighbourY = nodeY - 1; neighbourY <= nodeY + 1; neighbourY++)
                {
                    for (int neighbourX = nodeX - 1; neighbourX <= nodeX + 1; neighbourX++)
                    {
                        if (neighbourX < 0 || neighbourX >= NodesWidth ||neighbourY < 0 || neighbourY >= NodesHeight ||(neighbourX == nodeX && neighbourY == nodeY))
                        {
                            continue;
                        }

                        if (!map.IsNavigatable(neighbourX, neighbourY))
                        {
                            continue;
                        }

                        node.neighbour[connectedNodesIndex] = nodes[neighbourX + (neighbourY * NodesWidth)];

                        node.neighbourCost[connectedNodesIndex] =CalculateInitialCost(nodeX, nodeY, neighbourX, neighbourY);

                        connectedNodesIndex++;
                    }
                }
            }
        }
    }
    //calculate the cost of moving from the first node to the second node so we can give the cost to the pathfinding algorithm
    protected int CalculateInitialCost(int firstNodeX, int firstNodeY, int secondNodeX, int secondNodeY)
    {
        int xCost = Mathf.Abs(secondNodeX - firstNodeX);
        int yCost = Mathf.Abs(secondNodeY - firstNodeY);
        if ((xCost + yCost) < 2)
        {
            if (xCost > 0)
            {
                return movementXCost;
            }
            return movementYCost;
        }
        return movementDiagonalCost;

    }

    //creates the path 
    protected List<Node> GetFoundPath(Node endNode) 
    {
    List<Node> foundpath = new List<Node>();
        if (endNode != null) 
        {
        foundpath.Add(endNode);

            while (endNode.parent != null) 
            {
            foundpath.Add(endNode.parent);
                endNode = endNode.parent;
            }
            foundpath.Reverse();
        }
        return foundpath;
    }
}
