using UnityEngine;
using System.Collections.Generic;

namespace XIMULATOR.Core
{
    /// <summary>
    /// Manages NPC spawning, AI, and job assignments
    /// </summary>
    public class NPCManager : MonoBehaviour
    {
        [Header("NPC Settings")]
        [SerializeField] private int maxNPCs = 200;
        [SerializeField] private float npcSpawnRate = 0.5f;

        [Header("References")]
        [SerializeField] private GameObject npcPrefab;

        private List<NPC> activeNPCs = new List<NPC>();
        private Queue<Job> jobQueue = new Queue<Job>();
        private int npcIdCounter = 0;

        private float spawnTimer = 0f;

        private void Start()
        {
            Debug.Log("✅ NPC Manager initialized");
        }

        private void Update()
        {
            if (GameManager.Instance.IsPaused)
                return;

            spawnTimer += Time.deltaTime;
            if (spawnTimer >= 1f / npcSpawnRate && activeNPCs.Count < maxNPCs)
            {
                SpawnNPC();
                spawnTimer = 0f;
            }

            foreach (var npc in activeNPCs)
            {
                npc.UpdateNPC();
            }
        }

        private void SpawnNPC()
        {
            NPC npc = new NPC
            {
                Id = npcIdCounter++,
                Name = $"NPC_{npcIdCounter}",
                Position = Random.insideUnitSphere * 10f,
                CurrentJob = null,
                Happiness = 50f,
                Energy = 100f,
                IsWorking = false
            };

            activeNPCs.Add(npc);
            Debug.Log($"👤 NPC spawned: {npc.Name}");
        }

        public void AssignJobToNPC(NPC npc, Job job)
        {
            if (npc != null)
            {
                npc.CurrentJob = job;
                npc.IsWorking = true;
                Debug.Log($"📋 Job assigned to {npc.Name}: {job.JobType}");
            }
        }

        public List<NPC> GetAllNPCs() => activeNPCs;
        public int GetActiveNPCCount() => activeNPCs.Count;
    }

    public class NPC
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Vector3 Position { get; set; }
        public Job CurrentJob { get; set; }
        public float Happiness { get; set; }
        public float Energy { get; set; }
        public bool IsWorking { get; set; }
        public NPCState State { get; set; } = NPCState.Idle;

        public void UpdateNPC()
        {
            if (IsWorking && CurrentJob != null)
            {
                Energy -= Time.deltaTime * 0.1f;
                Happiness -= Time.deltaTime * 0.05f;
            }
            else
            {
                Energy = Mathf.Min(100f, Energy + Time.deltaTime * 0.05f);
                Happiness = Mathf.Min(100f, Happiness + Time.deltaTime * 0.02f);
            }

            Energy = Mathf.Clamp(Energy, 0f, 100f);
            Happiness = Mathf.Clamp(Happiness, 0f, 100f);
        }
    }

    public class Job
    {
        public int Id { get; set; }
        public JobType JobType { get; set; }
        public Vector3 WorkLocation { get; set; }
        public float Duration { get; set; }
        public float Progress { get; set; }
        public bool IsCompleted { get; set; }
    }

    public enum NPCState { Idle, Walking, Working, Eating, Sleeping, Resting }
    public enum JobType { Construction, Cleaning, Maintenance, Medical, Security, Service }
}
