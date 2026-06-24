using UnityEngine;

public interface IUsableItem
{
    string ItemName { get; }
    string Description { get; }
    void Use(GameObject user, GameObject item);
}