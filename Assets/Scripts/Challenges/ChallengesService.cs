using System.Collections.Generic;
using UnityEngine;

namespace SiWoC.Stackopolis.Challenges
{
    /// <summary>
    /// Catalog of challenge definitions. Singleton started at boot (DontDestroyOnLoad).
    /// </summary>
    public class ChallengesService : MonoBehaviour
    {
        public static ChallengesService Instance { get; private set; }

        [SerializeField] List<ChallengeDefinition> challenges = new List<ChallengeDefinition>();

        public IReadOnlyList<ChallengeDefinition> Challenges => challenges;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
}
