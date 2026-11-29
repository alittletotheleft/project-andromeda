using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextAnimate : MonoBehaviour
{
    public enum AnimationType
    {
        None,
        Typewriter,     // Reveals characters one by one
        Cursor,         // Blinking cursor at end of text
        Flash,          // Text fades/pulses in and out
        Wave            // Sine-wave vertical motion per character
    }

    [System.Serializable]
    public class TextAnimationEntry
    {
        public TMP_Text target;

        [Header("Animation")]
        public AnimationType type = AnimationType.Typewriter;

        [Header("Typewriter Settings")]
        [Tooltip("Seconds between each character")]
        public float charDelay = 0.05f;
        public bool typewriterUseUnscaledTime = false;

        [Header("Cursor Settings")]
        public string cursorChar = "|";
        public float cursorBlinkInterval = 0.5f;
        [Tooltip("Whether the cursor blinks or stays solid (useful alongside a typewriter)")]
        public bool cursorBlink = true;

        [Header("Flash Settings")]
        public float flashSpeed = 2f;
        public float flashMinAlpha = 0.2f;
        public float flashMaxAlpha = 1f;

        [Header("Wave Settings")]
        public float waveAmplitude = 5f;
        public float waveFrequency = 2f;
        public float waveSpeed = 3f;

        [Header("Auto Play")]
        public bool playOnStart = true;
    }

    [SerializeField]
    private List<TextAnimationEntry> entries = new List<TextAnimationEntry>();

    // Cache original text + runtime coroutines so we can stop things cleanly
    private readonly Dictionary<TMP_Text, string> _originalTexts = new Dictionary<TMP_Text, string>();
    private readonly Dictionary<TMP_Text, Coroutine> _runningCoroutines = new Dictionary<TMP_Text, Coroutine>();
    // For wave: cache the TMP mesh so we can animate vertices
    private readonly Dictionary<TMP_Text, TMP_TextInfo> _cachedInfo = new Dictionary<TMP_Text, TMP_TextInfo>();

    private void Start()
    {
        foreach (var entry in entries)
        {
            if (entry.target == null) continue;
            _originalTexts[entry.target] = entry.target.text;
            if (entry.playOnStart)
                Play(entry);
        }
    }


    public void Play(TextAnimationEntry entry)
    {
        if (entry == null || entry.target == null) return;

        // Stop any existing animation on this text
        Stop(entry.target);

        var target = entry.target;
        if (!_originalTexts.ContainsKey(target))
            _originalTexts[target] = target.text;

        // Reset to original
        target.text = _originalTexts[target];
        target.alpha = 1f;

        Coroutine c = entry.type switch
        {
            AnimationType.Typewriter => StartCoroutine(TypewriterRoutine(entry)),
            AnimationType.Cursor     => StartCoroutine(CursorRoutine(entry)),
            AnimationType.Flash      => StartCoroutine(FlashRoutine(entry)),
            AnimationType.Wave       => StartCoroutine(WaveRoutine(entry)),
            _ => null
        };

        if (c != null) _runningCoroutines[target] = c;
    }


    public void PlayAll()
    {
        foreach (var entry in entries) Play(entry);
    }


    public void Stop(TMP_Text target)
    {
        if (target == null) return;

        if (_runningCoroutines.TryGetValue(target, out var c) && c != null)
            StopCoroutine(c);
        _runningCoroutines.Remove(target);

        // Restore original alpha & text
        target.alpha = 1f;
        if (_originalTexts.TryGetValue(target, out var original))
            target.text = original;

        // Reset wave vertices
        target.ForceMeshUpdate();
    }

    public void StopAll()
    {
        foreach (var entry in entries)
            if (entry.target != null) Stop(entry.target);
    }

    
    private IEnumerator TypewriterRoutine(TextAnimationEntry entry)
    {
        var target = entry.target;
        string fullText = _originalTexts[target];
        target.text = "";

        for (int i = 0; i <= fullText.Length; i++)
        {
            target.text = fullText.Substring(0, i);
            yield return entry.typewriterUseUnscaledTime
                ? new WaitForSecondsRealtime(entry.charDelay)
                : new WaitForSeconds(entry.charDelay);
        }

        target.text = fullText;
        _runningCoroutines.Remove(target);
    }

    private IEnumerator CursorRoutine(TextAnimationEntry entry)
    {
        var target = entry.target;
        string baseText = _originalTexts[target];
        string cursor = entry.cursorChar;
        bool visible = true;
        float t = 0f;

        while (true)
        {
            if (!entry.cursorBlink)
            {
                visible = true;
            }
            else
            {
                t += Time.deltaTime;
                if (t >= entry.cursorBlinkInterval)
                {
                    t = 0f;
                    visible = !visible;
                }
            }

            target.text = baseText + (visible ? cursor : "");
            yield return null;
        }
    }

    private IEnumerator FlashRoutine(TextAnimationEntry entry)
    {
        var target = entry.target;
        float time = 0f;

        while (true)
        {
            time += Time.deltaTime * entry.flashSpeed;
            float alpha = Mathf.Lerp(
                entry.flashMinAlpha,
                entry.flashMaxAlpha,
                (Mathf.Sin(time) + 1f) * 0.5f
            );
            target.alpha = alpha;
            yield return null;
        }
    }

    private IEnumerator WaveRoutine(TextAnimationEntry entry)
    {
        var target = entry.target;
        float elapsed = 0f;

        while (true)
        {
            elapsed += Time.deltaTime * entry.waveSpeed;
            target.ForceMeshUpdate();

            TMP_TextInfo textInfo = target.textInfo;
            for (int i = 0; i < textInfo.characterCount; i++)
            {
                TMP_CharacterInfo c = textInfo.characterInfo[i];
                if (!c.isVisible) continue;

                int materialIndex = c.materialReferenceIndex;
                int vertexIndex = c.vertexIndex;
                Vector3[] vertices = textInfo.meshInfo[materialIndex].vertices;

                // Base center of the character
                Vector3 offsetToMidBaseline = new Vector3(
                    (vertices[vertexIndex + 0].x + vertices[vertexIndex + 2].x) / 2f, 0f, 0f);

                float wave = Mathf.Sin(elapsed + i * entry.waveFrequency) * entry.waveAmplitude;

                for (int j = 0; j < 4; j++)
                    vertices[vertexIndex + j] += new Vector3(0, wave, 0) - offsetToMidBaseline;
            }

            // Push updated vertices back into the mesh
            for (int i = 0; i < textInfo.meshInfo.Length; i++)
            {
                TMP_MeshInfo meshInfo = textInfo.meshInfo[i];
                if (meshInfo.mesh == null) continue;
                meshInfo.mesh.vertices = meshInfo.vertices;
                target.UpdateGeometry(meshInfo.mesh, i);
            }

            yield return null;
        }
    }
}