using UnityEngine;

public enum WasteType { Biodegradable, Recyclable, Hazardous }

public class TrashItem : MonoBehaviour
{
    public WasteType type;
    public string itemName;
    [TextArea] public string tip;
    [HideInInspector] public Vector3 homePos;
    void Awake() { homePos = transform.position; }
}