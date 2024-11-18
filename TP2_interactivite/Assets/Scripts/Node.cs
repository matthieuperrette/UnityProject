using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Node : IHeapItem<Node>
{
    public bool walkable;
    public Vector2 worldPosition;
    public int gCost;
    public int hCost;
    public int gridX;
    public int gridY;

    public Node parent;
    private int _heapIndex;
    public Node(bool _walkable, Vector2 _worldPosition, int _gridX, int _gridY)
    {
        walkable = _walkable;
        worldPosition = _worldPosition;
        gridX = _gridX;
        gridY = _gridY;
    }

    public int fCost
    {
        get
        {
            return gCost + hCost;
        }
    }
     
   
    public int HeapIndex
    {
        get => _heapIndex;  
        set => _heapIndex = value;  
    }

    public int CompareTo(Node nodeToCompare)
    {
        if (nodeToCompare == null) 
            return 1;  

        int compare = fCost.CompareTo(nodeToCompare.fCost);
        if (compare == 0)
        {
            compare = hCost.CompareTo(nodeToCompare.hCost);
        }
        return -compare; 
        
        // int compare = fCost.CompareTo(nodeodeToCompare);
        // if (compare == 0)
        //     compare = hCost.CompareTo(nodeodeToCompare);
        // return -compare;
    }

}
