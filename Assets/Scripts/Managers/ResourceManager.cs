using UnityEngine;
using System;

namespace XIMULATOR.Core
{
    /// <summary>
    /// Manages game resources (money, materials, food, medicine, energy)
    /// </summary>
    public class ResourceManager : MonoBehaviour
    {
        [Header("Starting Resources")]
        [SerializeField] private float startingMoney = 50000f;
        [SerializeField] private float startingMaterials = 1000f;
        [SerializeField] private float startingFood = 500f;
        [SerializeField] private float startingMedicine = 200f;
        [SerializeField] private float startingEnergy = 1000f;

        private Resources currentResources;

        public event Action<Resources> OnResourcesChanged;

        private void Start()
        {
            InitializeResources();
        }

        private void InitializeResources()
        {
            currentResources = new Resources
            {
                Money = startingMoney,
                Materials = startingMaterials,
                Food = startingFood,
                Medicine = startingMedicine,
                Energy = startingEnergy
            };

            Debug.Log("✅ Resources initialized");
        }

        public bool TrySpendMoney(float amount)
        {
            if (currentResources.Money >= amount)
            {
                currentResources.Money -= amount;
                OnResourcesChanged?.Invoke(currentResources);
                return true;
            }
            return false;
        }

        public bool TrySpendMaterials(float amount)
        {
            if (currentResources.Materials >= amount)
            {
                currentResources.Materials -= amount;
                OnResourcesChanged?.Invoke(currentResources);
                return true;
            }
            return false;
        }

        public void AddMoney(float amount)
        {
            currentResources.Money += amount;
            OnResourcesChanged?.Invoke(currentResources);
        }

        public void AddMaterials(float amount)
        {
            currentResources.Materials += amount;
            OnResourcesChanged?.Invoke(currentResources);
        }

        public Resources GetCurrentResources() => currentResources;

        public float GetMoney() => currentResources.Money;
        public float GetMaterials() => currentResources.Materials;
    }

    [System.Serializable]
    public class Resources
    {
        public float Money;
        public float Materials;
        public float Food;
        public float Medicine;
        public float Energy;

        public override string ToString()
        {
            return $"💰${Money:F0} | 🧱{Materials:F0} | 🍖{Food:F0} | 💊{Medicine:F0} | ⚡{Energy:F0}";
        }
    }
}
