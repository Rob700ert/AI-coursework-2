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
