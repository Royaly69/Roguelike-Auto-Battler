using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Transform fill;
    [SerializeField] private float width = 1f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0.9f, 0f);

    private Unit unit;
    private Transform follow;
    private Camera cam;

    public void Init(Unit unit, Transform follow)
    {
        this.unit = unit;
        this.follow = follow;
        cam = Camera.main;
        unit.OnHealthChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (unit != null) unit.OnHealthChanged -= Refresh;
    }

    private void Refresh()
    {
        float pct = Mathf.Clamp01(unit.CurrentHP / unit.MaxHP);

        // Shrink from the right: scale the width and shift so the left edge stays fixed
        fill.localScale = new Vector3(pct * width, fill.localScale.y, fill.localScale.z);
        fill.localPosition = new Vector3((pct - 1f) * width * 0.5f, fill.localPosition.y, fill.localPosition.z);
    }

    private void LateUpdate()
    {
        if (follow == null) { Destroy(gameObject); return; }   // unit view is gone, so the bar goes too

        transform.position = follow.position + offset;
        if (cam != null) transform.rotation = cam.transform.rotation;   // always face the camera
    }
}