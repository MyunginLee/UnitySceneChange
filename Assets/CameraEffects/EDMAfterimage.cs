using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

[AddComponentMenu("Rendering/EDM Afterimage")]
[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public sealed class EDMAfterimage : MonoBehaviour
{
    [SerializeField, Range(0.05f, 2f)]
    [Tooltip("Fade time in seconds. Higher values leave longer trails.")]
    public float trailSeconds = 0.35f;

    private static readonly int HistoryId = Shader.PropertyToID("_History");
    private static readonly int DecayId = Shader.PropertyToID("_Decay");

    private Material material;
    private RenderTexture history;
    private RenderTexture composite;
    private double lastRenderTime;
    private bool hasHistory;

    private void OnEnable()
    {
        // The bundled shader is included in builds and needs no Inspector assignment.
        Shader shader = Resources.Load<Shader>("EDMAfterimage");
        if (shader == null || !shader.isSupported)
        {
            Debug.LogWarning("EDM Afterimage could not load its shader on this device.", this);
            return;
        }

        material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
    }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (material == null || source.dimension != TextureDimension.Tex2D || !EnsureBuffers(source))
        {
            Graphics.Blit(source, destination);
            return;
        }

        double now = Time.unscaledTimeAsDouble;
        float elapsed = (float)(now - lastRenderTime);
        float decay = hasHistory ? Mathf.Exp(-elapsed / Mathf.Max(trailSeconds, 0.05f)) : 0f;
        material.SetFloat(DecayId, decay);
        material.SetTexture(HistoryId, history);

        // Render into the other buffer so the shader can safely read last frame's result.
        Graphics.Blit(source, composite, material, 0);
        Graphics.Blit(composite, destination);
        (history, composite) = (composite, history);
        lastRenderTime = now;
        hasHistory = true;
    }

    private bool EnsureBuffers(RenderTexture source)
    {
        if (history != null && history.IsCreated() && composite.IsCreated() &&
            history.width == source.width && history.height == source.height &&
            history.graphicsFormat == source.graphicsFormat)
        {
            return true;
        }

        ReleaseBuffers();
        var descriptor = new RenderTextureDescriptor(source.width, source.height, source.graphicsFormat,
            GraphicsFormat.None);
        history = CreateBuffer(descriptor, "EDM Afterimage History");
        composite = CreateBuffer(descriptor, "EDM Afterimage Composite");
        if (history.Create() && composite.Create())
        {
            return true;
        }

        ReleaseBuffers();
        return false;
    }

    private static RenderTexture CreateBuffer(RenderTextureDescriptor descriptor, string bufferName)
    {
        return new RenderTexture(descriptor)
        {
            name = bufferName,
            hideFlags = HideFlags.HideAndDontSave,
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
    }

    private void OnDisable()
    {
        ReleaseBuffers();
        Destroy(material);
        material = null;
    }

    private void ReleaseBuffers()
    {
        ReleaseBuffer(ref history);
        ReleaseBuffer(ref composite);
        hasHistory = false;
    }

    private static void ReleaseBuffer(ref RenderTexture buffer)
    {
        if (buffer == null)
        {
            return;
        }

        buffer.Release();
        Destroy(buffer);
        buffer = null;
    }
}
