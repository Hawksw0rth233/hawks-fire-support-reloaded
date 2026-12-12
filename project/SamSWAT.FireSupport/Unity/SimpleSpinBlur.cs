using UnityEngine;

namespace SamSWAT.FireSupport.ArysReloaded.Unity;

// Field names and order are part of the existing helicopter prefab's serialized layout.
public class SimpleSpinBlur : UpdatableComponentBase
{
    public int shutterSpeed = 4;
    public int samples = 8;
    public float alphaOffset;
    public bool enableGPUInstancing;
    public float angularVelocityCutoff;

    private Mesh rotor;
    private MeshRenderer surface;
    private Quaternion previous;
    private MaterialPropertyBlock properties;
    private static readonly int Tint = Shader.PropertyToID("_Color");

    protected override void OnStart()
    {
        rotor = GetComponent<MeshFilter>().sharedMesh;
        surface = GetComponent<MeshRenderer>();
        previous = transform.rotation;
        properties = new MaterialPropertyBlock();
        HasFinishedInitialization = true;
    }

    public override void ManualUpdate()
    {
        Quaternion current = transform.rotation;
        Quaternion delta = current * Quaternion.Inverse(previous);
        previous = current;
        if (!surface.enabled || !surface.isVisible || !rotor)
            return;

        Material material = surface.sharedMaterial;
        if (!material || !material.HasProperty(Tint))
            return;

        float angle = Quaternion.Angle(Quaternion.identity, delta);
        if (angle <= Mathf.Max(0.1f, angularVelocityCutoff))
            return;

        int count = Mathf.Clamp(samples, 1, 50);
        float sweep = Mathf.Min(120f / angle, Mathf.Max(1, shutterSpeed) * 0.5f);
        Color tint = material.color;
        tint.a = Mathf.Clamp01(tint.a / count + alphaOffset);
        properties.SetColor(Tint, tint);
        Vector3 center = transform.position;
        Vector3 scale = transform.lossyScale;
        Quaternion reverse = Quaternion.Inverse(delta);
        for (int i = 1; i <= count; i++)
        {
            Quaternion pose = Quaternion.SlerpUnclamped(Quaternion.identity, reverse, sweep * i / count) * current;
            Graphics.DrawMesh(rotor, Matrix4x4.TRS(center, pose, scale), material, gameObject.layer,
                null, 0, properties, UnityEngine.Rendering.ShadowCastingMode.Off, false);
        }
    }
}
