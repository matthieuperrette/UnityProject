using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grid : MonoBehaviour
{
    public bool displayGridGizmos;
    public Transform player1;
    public LayerMask unwalkable;
    public Vector2 gridWorldSize;
    public float nodeRadius;
    Node[,] grid;

    float nodeDiameter;
    int gridSizeX, gridSizeY;

    void Awake()
    {
        nodeDiameter = nodeRadius * 2;
        gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeDiameter); // Nombre de cellules en X
        gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeDiameter); // Nombre de cellules en Y
        CreateGrid();
    }

    public int MaxSize
    {
        get
        {
            return gridSizeX * gridSizeY;
        }
    }
    void CreateGrid()
    {
        grid = new Node[gridSizeX, gridSizeY];
        Vector2 worldBottomLeft = (Vector2)transform.position - Vector2.right * gridWorldSize.x / 2 -
                                  Vector2.up * gridWorldSize.y / 2;

        // Remplir la grille avec des nodes
        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                // Calculer la position du worldpoint de chaque cellule
                Vector2 worldPoint = worldBottomLeft + Vector2.right * (x * nodeDiameter + nodeRadius) +
                                     Vector2.up * (y * nodeDiameter + nodeRadius);

                // Vérifier si la cellule est traversable ou non (utiliser Physics2D pour la 2D)
                bool walkable = !(Physics2D.OverlapCircle(worldPoint, nodeRadius, unwalkable));

                grid[x, y] = new Node(walkable, worldPoint,x,y);
            }
        }
    }

    public List<Node> GetNeighbours(Node node)
    {
        List<Node> neighbours = new List<Node>();
        for (int x = -1; x <= 1; x++)
        {
            for (int y =- 1; y <= 1; y++)
            {
                if (x==0 && y==0) 
                    continue;
                int checkX = node.gridX + x;
                int checkY = node.gridY + y;

                if (checkX>=0 && checkX<gridSizeX && checkY>=0 && checkY<gridSizeY)
                {
                    neighbours.Add(grid[checkX, checkY]);
                }
            }
        }
        return neighbours;
    }

   
    public Node NodeFromWorldPoint(Vector2 worldPoint)
    {
        float percentX= (worldPoint.x + gridWorldSize.x/2) /gridWorldSize.x;
        float percentY= (worldPoint.y + gridWorldSize.y/2) /gridWorldSize.y;
        
        percentX = Mathf.Clamp01(percentX);
        percentY = Mathf.Clamp01(percentY);
        
        int x = Mathf.RoundToInt((gridSizeX - 1) * percentX);
        int y = Mathf.RoundToInt((gridSizeY - 1) * percentY);
   
        return grid[x, y];
        
        
        
    }

// Fonction pour dessiner la grille dans l'éditeur Unity avec Gizmos
   
    void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position, new Vector3(gridWorldSize.x, gridWorldSize.y, 1));
       
            if (grid != null && displayGridGizmos)
            { 
                foreach (Node n in grid)
                {
                    Gizmos.color = n.walkable ? Color.white : Color.red; // Si traversable, couleur blanche, sinon rouge
                        
                    Gizmos.DrawCube(n.worldPosition, Vector3.one * (nodeDiameter - 0.1f)); // Dessiner chaque cellule
                }
            }
        }
        
    
}
