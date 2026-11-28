using System.Collections.Generic;
using UnityEngine;

public class ShelfController : MonoBehaviour
{
    [SerializeField]
    private List<Transform> displaySlots = new List<Transform>();

    [SerializeField]
    private List<GameObject> productPrefabs = new List<GameObject>();

    private void Start()
    {
        DisplayProducts();
    }

    public void DisplayProducts()
    {
        if (displaySlots.Count == 0)
        {
            Debug.LogWarning("Kệ chưa có vị trí trưng bày.");
            return;
        }

        for (int i = 0; i < displaySlots.Count; i++)
        {
            if (i >= productPrefabs.Count)
                break;

            if (productPrefabs[i] == null || displaySlots[i] == null)
                continue;

            // Xóa sản phẩm cũ trên slot (nếu có) trước khi bày mới
            foreach (Transform child in displaySlots[i])
            {
                Destroy(child.gameObject);
            }

            Instantiate(
                productPrefabs[i],
                displaySlots[i].position,
                displaySlots[i].rotation,
                displaySlots[i]
            );
        }
    }
}