using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Diagnostics;
using System;
public class PathFinding : MonoBehaviour
{ 
  PathRequestManager requestManager;
  Grid grid;
  
  void Awake()
  {
    requestManager=GetComponent<PathRequestManager>();
    grid = GetComponent<Grid>();
  }

  
  IEnumerator FindPath(Vector2 startPos, Vector2 targetPos)
  {
    Stopwatch sw= Stopwatch.StartNew();
    sw.Start();
    Vector2[] waypoints = new Vector2[0] ;
    bool pathSuccess=false;
    
    Node startNode = grid.NodeFromWorldPoint(startPos);
    Node targetNode = grid.NodeFromWorldPoint(targetPos);
   
    if (startNode.walkable && targetNode.walkable)
      {

        Heap<Node> openSet = new Heap<Node>(grid.MaxSize);
        HashSet<Node> closedSet = new HashSet<Node>();
        openSet .Add(startNode);

        while (openSet.Count > 0)
        {
          Node currentNode = openSet.RemoveFirst();

          closedSet.Add(currentNode);
          // si on trouve le target on arrete
          if (currentNode == targetNode)
          {
            sw.Stop();
            print("PathFinding took " + sw.ElapsedMilliseconds + "ms");
            pathSuccess = true;
            break;
          }

          foreach (Node neighbour in grid.GetNeighbours(currentNode))
          {
            if (!neighbour.walkable || closedSet.Contains(neighbour))
            {
              continue;
            }
            int newMovementCostToNeighboor = currentNode.gCost + getDistance(currentNode, neighbour);
            // remplacament des poids des nouveaux voisins
            if (newMovementCostToNeighboor< neighbour.gCost || !openSet.Contains(neighbour))
            {
              neighbour.gCost = newMovementCostToNeighboor;  
              neighbour.hCost = getDistance(neighbour, targetNode);
              neighbour.parent = currentNode;
              // ajout des voisins dans le open set
              
              if (!openSet.Contains(neighbour))
              {
                openSet.Add(neighbour);
              }
              else
              {
                openSet.UpdateItem(neighbour);
              }
            }
        
          }
        }
      }
    yield return null;
    if (pathSuccess)
    {
      waypoints=  retracePath(startNode, targetNode);
    }
    requestManager.FinishProcessingPath(waypoints,pathSuccess);
    
  }

  public void StartFindPath(Vector2 startPos, Vector2 targetPos)
  {
    StartCoroutine(FindPath(startPos, targetPos));
  }
  Vector2[] retracePath(Node startNode, Node endNode)
  {
    List<Node> path = new List<Node>();
    Node currentNode = endNode;
    // on revient au point de départ
    while (currentNode != startNode)
    {
      path.Add(currentNode);
      currentNode = currentNode.parent;
    }
    Vector2[] waypoints = simplifyPath(path);
    Array.Reverse(waypoints);
  
    return waypoints;
   
  }

  Vector2[] simplifyPath(List<Node> path)
  {
    List<Vector2> waypoints = new List<Vector2>();
    Vector2 directionOld= Vector2.zero;

    for (int i = 1; i < path.Count; i++)
    {
      Vector2 directionNew = new Vector2(path[i-1].gridX - path[i].gridX, path[i-1].gridY - path[i].gridY);
      if (directionNew != directionOld)
      {
        waypoints.Add(path[i].worldPosition);
      }
      directionOld = directionNew;
    }
    return waypoints.ToArray();
  }
  int getDistance(Node nodeA, Node nodeB)
  {
    int dstX = Mathf.Abs(nodeA.gridX - nodeB.gridX);
    int dstY = Mathf.Abs(nodeA.gridY - nodeB.gridY);
    if (dstX > dstY)
      return 14 * dstY + 10 * (dstX - dstY);
    
    return 14 * dstX + 10 * (dstY - dstX);
    
  }
}
