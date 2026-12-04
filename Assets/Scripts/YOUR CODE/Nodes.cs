using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;



public class Node : IComparable<Node>
{
    public int x;

    public int y;

    public int fc;

    public int gc;

    public int hc;

    public Node[] neighbour;
    
    public Node parent;

    public int[] neighbourCost;

    public int VisitOrder = -1;

    public bool onOpenList;

    public bool onCloseList;

    /// <summary>
    /// This interface function is used so that a node can be sorted in the way want so that a data structure such as a List
    /// can be used like a priority queue
    /// </summary>
    /// <param name="otherNode">The incoming other node to compare against</param>
    /// <returns>-1 to put this node first, 1 to put otherNode first, 0 indicates both nodes are at the same sort level</returns>

    public int CompareTo(Node otherNode)
    {
        if (fc < otherNode.fc)
        {
            return -1;
        }
        else if (fc > otherNode.fc)
        {
            return 1;
        }

        return 0;
    }
    
    public void Reset()
    {
        parent = null;
        fc = 0;
        gc = 0;
        hc = 0;
        onOpenList = false;
        onCloseList = false;
        VisitOrder = -1;
    }

}
