using UnityEngine;

//shows name of 3D model in the inventory table
public class DeskItem : MonoBehaviour
{
    public string Label { get; private set; }
    public bool CanInspect { get; private set; }

    private Vector3 normalScale;

    public void Setup(string label)
    {
        Label = label;
        normalScale = transform.localScale;
    }

    public void SetHighlighted(bool on)
    {
        transform.localScale = on ? normalScale * 1.15f : normalScale;
    }
 
    public void Setup(string label, bool canInspect = false)
    {
        Label = label;
        CanInspect = canInspect;
        normalScale = transform.localScale;
    }
}