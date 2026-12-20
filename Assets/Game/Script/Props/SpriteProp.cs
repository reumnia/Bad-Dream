using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshRenderer))]
public class SpriteProp : MonoBehaviour
{
    public Sprite sprite;
    public float height = 2f;
    public bool autoAspect = true;

    MeshRenderer mr;
    MaterialPropertyBlock mpb;

    void OnEnable()  { Apply(); }
    void OnValidate() { Apply(); }

    void Apply()
    {
        if (!mr) mr = GetComponent<MeshRenderer>();
        if (sprite == null || mr == null) return;
        if (mpb == null) mpb = new MaterialPropertyBlock();

        mr.GetPropertyBlock(mpb);
        mpb.SetTexture("_BaseMap", sprite.texture);
        mr.SetPropertyBlock(mpb);

        if (autoAspect)
        {
            float aspect = sprite.rect.width / sprite.rect.height;
            transform.localScale = new Vector3(height * aspect, height, 1f);
        }
    }
}