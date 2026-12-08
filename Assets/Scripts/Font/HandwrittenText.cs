using TMPro;
using UnityEngine;

// Randomizes the letters in the text to make it seem more handwritten
[ExecuteAlways]
[RequireComponent(typeof(TMP_Text))]
public class HandwrittenText : MonoBehaviour
{
    [SerializeField] private float maxTilt = 3f;
    [SerializeField] private float maxShift = 0.03f;
    [SerializeField] private int seed = 1;

    private TMP_Text text;

    private void OnEnable()
    {
        text = GetComponent<TMP_Text>();
        text.OnPreRenderText += Nudge;
        text.ForceMeshUpdate();
    }

    private void OnDisable()
    {
        text.OnPreRenderText -= Nudge;
    }

    private void OnValidate()
    {
        if (text != null)
            text.havePropertiesChanged = true;
    }

    private void Nudge(TMP_TextInfo info)
    {
        System.Random random = new System.Random(seed);
        float Range(float max) => ((float)random.NextDouble() * 2f - 1f) * max;

        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo c = info.characterInfo[i];
            if (!c.isVisible)
                continue;

            Vector3[] vertices = info.meshInfo[c.materialReferenceIndex].vertices;
            Vector3 center = (vertices[c.vertexIndex] + vertices[c.vertexIndex + 2]) / 2f;
            Vector3 shift = Vector3.up * Range(maxShift) * (c.ascender - c.descender);
            Quaternion tilt = Quaternion.Euler(0f, 0f, Range(maxTilt));

            for (int v = 0; v < 4; v++)
            {
                int index = c.vertexIndex + v;
                vertices[index] = center + tilt * (vertices[index] - center) + shift;
            }
        }
    }
}