using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PathRequestManager : MonoBehaviour
{
  Queue<PathRequest> pathRequestsQueue = new Queue<PathRequest>();
  PathRequest currentPathRequest;
  PathFinding pathFinding;
   bool isProcessingPath;
  static PathRequestManager instance;

  void Awake()
  {
    instance = this;
    pathFinding = GetComponent<PathFinding>();
  }
// on obtient un path a l'aide du pathfinder A* sur l'unité choisie
  public static void RequestPath(Vector2 pathStart, Vector2 pathEnd, Action<Vector2[], bool> callback)
  {
    PathRequest newRequest = new PathRequest(pathStart, pathEnd, callback);
    instance.pathRequestsQueue.Enqueue(newRequest);
    instance.TryProcessNext();
  }

// proceder au choix du prochain chemin en l'absence d'un calcul en cours
  void TryProcessNext()
  {
    if (!isProcessingPath && pathRequestsQueue.Count > 0)
    {
      currentPathRequest = pathRequestsQueue.Dequeue();
      isProcessingPath = true;
      pathFinding.StartFindPath(currentPathRequest.pathStart, currentPathRequest.pathEnd);
    }
  }

  public void FinishProcessingPath(Vector2[] path, bool success)
  {
    currentPathRequest.callback(path, success);
    isProcessingPath = false;
    TryProcessNext();
  }
struct PathRequest
  {
    public Vector2 pathStart;
    public Vector2 pathEnd;
    public Action<Vector2[], bool> callback;

    public PathRequest(Vector2 _start, Vector2 _end, Action<Vector2[], bool> _callback)
    {
      pathStart = _start;
      pathEnd = _end;
      callback = _callback;
    }
  }
}
