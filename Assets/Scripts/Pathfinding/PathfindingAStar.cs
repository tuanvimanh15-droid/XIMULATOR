using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace XIMULATOR.Pathfinding
{
    /// <summary>
    /// A* pathfinding algorithm for NPC movement
    /// </summary>
    public class PathfindingAStar : MonoBehaviour
    {
        public static List<Vector3> FindPath(Vector3 start, Vector3 goal, CityManager cityManager)
        {
            var (startX, startY) = cityManager.WorldToGridPosition(start);
            var (goalX, goalY) = cityManager.WorldToGridPosition(goal);

            var openSet = new HashSet<Node>();
            var closedSet = new HashSet<Node>();

            var startNode = new Node(startX, startY, 0, Heuristic(startX, startY, goalX, goalY));
            openSet.Add(startNode);

            while (openSet.Count > 0)
            {
                var current = openSet.OrderBy(n => n.F).First();

                if (current.X == goalX && current.Y == goalY)
                {
                    return ReconstructPath(current);
                }

                openSet.Remove(current);
                closedSet.Add(current);

                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        if (dx == 0 && dy == 0) continue;

                        int newX = current.X + dx;
                        int newY = current.Y + dy;

                        if (newX < 0 || newX >= cityManager.GetGridWidth() || 
                            newY < 0 || newY >= cityManager.GetGridHeight())
                            continue;

                        if (closedSet.Any(n => n.X == newX && n.Y == newY))
                            continue;

                        float newG = current.G + (Mathf.Abs(dx) + Mathf.Abs(dy) == 2 ? 1.414f : 1f);
                        float newH = Heuristic(newX, newY, goalX, goalY);
                        var neighbor = new Node(newX, newY, newG, newH) { Parent = current };

                        var existingNode = openSet.FirstOrDefault(n => n.X == newX && n.Y == newY);
                        if (existingNode != null && newG < existingNode.G)
                        {
                            openSet.Remove(existingNode);
                            openSet.Add(neighbor);
                        }
                        else if (existingNode == null)
                        {
                            openSet.Add(neighbor);
                        }
                    }
                }
            }

            return new List<Vector3>();
        }

        private static float Heuristic(int x, int y, int goalX, int goalY)
        {
            return Mathf.Abs(x - goalX) + Mathf.Abs(y - goalY);
        }

        private static List<Vector3> ReconstructPath(Node node)
        {
            var path = new List<Vector3>();
            var current = node;

            while (current != null)
            {
                path.Add(new Vector3(current.X, 0, current.Y));
                current = current.Parent;
            }

            path.Reverse();
            return path;
        }

        private class Node
        {
            public int X { get; set; }
            public int Y { get; set; }
            public float G { get; set; }
            public float H { get; set; }
            public float F { get => G + H; }
            public Node Parent { get; set; }

            public Node(int x, int y, float g, float h)
            {
                X = x;
                Y = y;
                G = g;
                H = h;
            }
        }
    }
}
