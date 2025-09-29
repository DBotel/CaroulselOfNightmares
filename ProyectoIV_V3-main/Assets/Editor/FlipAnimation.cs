using UnityEditor;
using UnityEngine;

public class AnimationClipFlipper
{
    [MenuItem("Tools/Flip Animation Clip Keyframes (Accurate)")]
    static void FlipClip()
    {
        if (Selection.activeObject is AnimationClip clip)
        {
            Debug.Log($"[Flip] Flipping clip: {clip.name}");

            // Encontrar el tiempo máximo real de los keyframes
            float maxTime = 0f;
            var curves = AnimationUtility.GetAllCurves(clip, true);

            foreach (var curveData in curves)
            {
                if (curveData.curve.keys.Length > 0)
                {
                    float lastKeyTime = curveData.curve.keys[^1].time;
                    if (lastKeyTime > maxTime)
                        maxTime = lastKeyTime;
                }
            }

            // Invertir las curvas
            foreach (var curveData in curves)
            {
                var originalKeys = curveData.curve.keys;
                Keyframe[] flippedKeys = new Keyframe[originalKeys.Length];

                for (int i = 0; i < originalKeys.Length; i++)
                {
                    var key = originalKeys[i];
                    var flippedTime = maxTime - key.time;

                    flippedKeys[i] = new Keyframe(flippedTime, key.value, -key.outTangent, -key.inTangent)
                    {
                        inWeight = key.inWeight,
                        outWeight = key.outWeight,
                        weightedMode = key.weightedMode
                    };
                }

                System.Array.Sort(flippedKeys, (a, b) => a.time.CompareTo(b.time));

                AnimationCurve flippedCurve = new AnimationCurve(flippedKeys);
                clip.SetCurve(curveData.path, curveData.type, curveData.propertyName, flippedCurve);
            }

            Debug.Log($"[Flip] Successfully flipped '{clip.name}' over max time: {maxTime:F2} seconds");
        }
        else
        {
            Debug.LogWarning("Selecciona un AnimationClip desde el panel del Proyecto.");
        }
    }
}