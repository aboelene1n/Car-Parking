using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Red flash on the car and a camera shake every time you crash.
public class CrashFeedback : MonoBehaviour
{
    [Header("Camera shake")]
    public float shakeDuration = 0.3f;
    public float shakeStrength = 0.35f;     // metres

    [Header("Car flash")]
    public Color flashColor = new Color(1f, 0.1f, 0.1f, 1f);
    public float flashDuration = 0.18f;
    [SerializeField] ParticleSystem impactEffect;

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int ColorId = Shader.PropertyToID("_Color");

    CrashCounter crashes;
    Transform cam;
    Vector3 camBaseLocalPos;
    readonly List<Renderer> bodyParts = new List<Renderer>();
    MaterialPropertyBlock block;
    Coroutine shakeRoutine, flashRoutine;

    void Start()
    {
        crashes = FindFirstObjectByType<CrashCounter>();
        if (crashes == null) return;
        crashes.OnCrash += HandleCrash;

        Camera c = crashes.GetComponentInChildren<Camera>();
        if (c != null) { cam = c.transform; camBaseLocalPos = cam.localPosition; }

        // paint only the car body, not glass, tyres, lights or plates
        foreach (Renderer r in crashes.GetComponentsInChildren<Renderer>())
        {
            if (!r.enabled) continue;
            string n = r.gameObject.name.ToLower();
            if (n.Contains("glass") || n.Contains("tire") || n.Contains("hub") || n.Contains("light")
                || n.Contains("plate") || n.Contains("grille") || n.Contains("mirror")) continue;
            bodyParts.Add(r);
        }
        block = new MaterialPropertyBlock();
    }

    void OnDestroy()
    {
        if (crashes != null) crashes.OnCrash -= HandleCrash;
    }

    void HandleCrash(bool pedestrian, Vector3 point, Vector3 normal)
    {
        if (!pedestrian && impactEffect != null)
            Instantiate(impactEffect, point + normal * 0.08f, Quaternion.LookRotation(normal));

        if (cam != null)
        {
            if (shakeRoutine != null) StopCoroutine(shakeRoutine);
            shakeRoutine = StartCoroutine(Shake(pedestrian ? 1.6f : 1f));
        }
        if (bodyParts.Count > 0)
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(Flash());
        }
    }

    IEnumerator Shake(float scale)
    {
        float t = 0f;
        while (t < shakeDuration)
        {
            t += Time.deltaTime;
            float fade = 1f - t / shakeDuration;
            Vector3 world = new Vector3(Random.Range(-1f, 1f), Random.Range(-0.4f, 0.4f), Random.Range(-1f, 1f)) * (shakeStrength * scale * fade);
            // the camera is a child of the (stretched) car, so convert the offset into its local space
            cam.localPosition = camBaseLocalPos + cam.parent.InverseTransformVector(world);
            yield return null;
        }
        cam.localPosition = camBaseLocalPos;
        shakeRoutine = null;
    }

    IEnumerator Flash()
    {
        block.Clear();
        block.SetColor(BaseColorId, flashColor);
        block.SetColor(ColorId, flashColor);
        foreach (Renderer r in bodyParts) r.SetPropertyBlock(block);
        yield return new WaitForSeconds(flashDuration);
        foreach (Renderer r in bodyParts) r.SetPropertyBlock(null);
        flashRoutine = null;
    }
}
