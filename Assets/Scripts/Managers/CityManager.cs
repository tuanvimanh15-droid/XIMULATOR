using UnityEngine;
using System.Collections.Generic;

namespace XIMULATOR.Core
{
    /// <summary>
    /// Manages city building and grid system
    /// </summary>
    public class CityManager : MonoBehaviour
    {
        [Header("Grid Settings")]
        [SerializeField] private int gridWidth = 50;
        [SerializeField] private int gridHeight = 50;
        [SerializeField] private float cellSize = 1f;

        [Header("Building Settings")]
        [SerializeField] private GameObject buildingPrefab;

        private GridCell[,] cityGrid;
        private Dictionary<int, Building> buildings = new Dictionary<int, Building>();
        private int buildingIdCounter = 0;

        private void Start()
        {
            InitializeGrid();
            Debug.Log($"✅ City initialized: {gridWidth}x{gridHeight} grid");
        }

        private void InitializeGrid()
        {
            cityGrid = new GridCell[gridWidth, gridHeight];

            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    cityGrid[x, y] = new GridCell(x, y);
                }
            }
        }

        public bool CanPlaceBuilding(int gridX, int gridY, int width, int height)
        {
            if (gridX + width > gridWidth || gridY + height > gridHeight)
                return false;

            for (int x = gridX; x < gridX + width; x++)
            {
                for (int y = gridY; y < gridY + height; y++)
                {
                    if (cityGrid[x, y].IsOccupied)
                        return false;
                }
            }

            return true;
        }

        public Building PlaceBuilding(BuildingType buildingType, int gridX, int gridY, int width, int height)
        {
            if (!CanPlaceBuilding(gridX, gridY, width, height))
            {
                Debug.LogWarning("❌ Cannot place building - space occupied");
                return null;
            }

            for (int x = gridX; x < gridX + width; x++)
            {
                for (int y = gridY; y < gridY + height; y++)
                {
                    cityGrid[x, y].IsOccupied = true;
                    cityGrid[x, y].BuildingId = buildingIdCounter;
                }
            }

            Building building = new Building
            {
                Id = buildingIdCounter++,
                BuildingType = buildingType,
                GridX = gridX,
                GridY = gridY,
                Width = width,
                Height = height,
                ConstructionProgress = 0f,
                IsConstructed = false
            };

            buildings[building.Id] = building;
            Debug.Log($"✅ Building placed: {buildingType} at ({gridX}, {gridY})");

            return building;
        }

        public Building GetBuilding(int buildingId)
        {
            return buildings.ContainsKey(buildingId) ? buildings[buildingId] : null;
        }

        public Vector3 GridToWorldPosition(int gridX, int gridY)
        {
            return new Vector3(gridX * cellSize, 0, gridY * cellSize);
        }

        public (int x, int y) WorldToGridPosition(Vector3 worldPos)
        {
            return ((int)(worldPos.x / cellSize), (int)(worldPos.z / cellSize));
        }

        public int GetGridWidth() => gridWidth;
        public int GetGridHeight() => gridHeight;
        public float GetCellSize() => cellSize;
    }

    public class GridCell
    {
        public int X { get; set; }
        public int Y { get; set; }
        public bool IsOccupied { get; set; }
        public int BuildingId { get; set; } = -1;

        public GridCell(int x, int y)
        {
            X = x;
            Y = y;
            IsOccupied = false;
        }
    }

    public class Building
    {
        public int Id { get; set; }
        public BuildingType BuildingType { get; set; }
        public int GridX { get; set; }
        public int GridY { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public float ConstructionProgress { get; set; }
        public bool IsConstructed { get; set; }
        public int Capacity { get; set; } = 100;
        public int CurrentOccupants { get; set; } = 0;
    }

    public enum BuildingType
    {
        Residential,
        Commercial,
        Hospital,
        Park,
        Road,
        PowerPlant,
        School
    }
}
