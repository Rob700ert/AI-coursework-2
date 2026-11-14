using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
public class PathfinderBase : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    protected const int NodesWidth = Map.MapWidth;
    protected const int NodesHeight = Map.MapWidth;

    private Map map;

    private byte[] mapData;

    

    [SerializeField]
    protected int movementXCost = 10;

    [SerializeField]
    protected int movementYCost = 10;

    [SerializeField]
    protected int movementDiagonalCost = 14;

    protected int movementDiagonalMinusXY;

    protected Node[] nodes;



    protected void Awake()
    {

        if (GameData.Instance == null)
        {
            Debug.LogError("GameData Instance is NULL!");
            return;
        }

        if (GameData.Instance.Map == null)
        {
            Debug.LogError("GameData Map is NULL!");
            return;
        }

        map = GameData.Instance.Map;
        mapData = map.GetMapData();

        movementDiagonalMinusXY = movementDiagonalCost - (movementXCost + movementYCost);
        CreateNodes();
        CreateNodeConnections();
    }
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

                // Count available neighbours
                for (int neighbourY = nodeY - 1; neighbourY <= nodeY + 1; neighbourY++)
                {
                    for (int neighbourX = nodeX - 1; neighbourX <= nodeX + 1; neighbourX++)
                    {
                        if (neighbourX < 0 || neighbourX >= NodesWidth ||
                            neighbourY < 0 || neighbourY >= NodesHeight ||
                            (neighbourX == nodeX && neighbourY == nodeY))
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
                        if (neighbourX < 0 || neighbourX >= NodesWidth ||
                            neighbourY < 0 || neighbourY >= NodesHeight ||
                            (neighbourX == nodeX && neighbourY == nodeY))
                        {
                            continue;
                        }

                        if (!map.IsNavigatable(neighbourX, neighbourY))
                        {
                            continue;
                        }

                        node.neighbour[connectedNodesIndex] =
                            nodes[neighbourX + (neighbourY * NodesWidth)];

                        node.neighbourCost[connectedNodesIndex] =
                            CalculateInitialCost(nodeX, nodeY, neighbourX, neighbourY);

                        connectedNodesIndex++;
                    }
                }
            }
        }
    }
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
