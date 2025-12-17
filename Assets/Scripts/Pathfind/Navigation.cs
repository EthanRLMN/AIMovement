using UnityEngine;

namespace Navigation
{
    struct Vector2Int
    {
        public int X;
        public int Y;

        public Vector2Int(int x = 0, int y = 0) { X = x; Y = y; }

        public static Vector2Int Zero => new Vector2Int();
    }
    

    public class Node
    {
        public Vector3 Position = Vector3.zero;
        public int Weight = 0;
    }
    

    public class Connection
    {
        public int Cost;
        public Node FromNode;
        public Node ToNode;
    }
}
