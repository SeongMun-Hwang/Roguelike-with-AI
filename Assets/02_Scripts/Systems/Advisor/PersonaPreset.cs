using System.Collections.Generic;
using UnityEngine;

namespace AI.Systems.Advisor
{
    [CreateAssetMenu(fileName = "New Persona", menuName = "AI/Persona")]
    public class PersonaPreset : ScriptableObject
    {
        [Header("Identity")]
        public string personaName;

        [TextArea(2, 5)]
        public string coreIdentity;

        [TextArea(2, 5)]
        public string personalitySummary;

        [Header("Speech Style")]
        public SpeechTone speechTone;

        [TextArea(2, 5)]
        public string speakingRules;

        [TextArea(2, 5)]
        public string forbiddenBehaviors;

        [Header("Behavior Bias")]
        [Range(-1f, 1f)]
        public float sarcasm;

        [Range(-1f, 1f)]
        public float empathy;

        [Range(-1f, 1f)]
        public float aggressiveness;

        [Range(-1f, 1f)]
        public float curiosity;

        [Header("Response Rules")]
        public int maxSentences = 2;

        public float responseCooldown = 15f;

        public bool allowQuestions = false;

        public bool reactsToFear = true;

        public bool reactsToGreed = true;

        public bool reactsToRepeatingMistakes = true;

        [Header("Few-shot Examples")]
        [TextArea(1, 3)]
        public List<string> exampleResponses = new();

        [Header("Presentation")]
        public Color themeColor = Color.white;
    }

    public enum SpeechTone
    {
        Cold,
        Supportive,
        Tactical,
        Mysterious,
        Aggressive,
        Melancholic
    }
}