using UnityEngine;

public class spikePrefabAnim : MonoBehaviour
{
    public GameObject prefabParent; // This should be the parent GameObject, not the child

    void Start()
    {
        Instantiate(prefabParent, new Vector3(0, 0, 0), Quaternion.identity);
        Instantiate(prefabParent, new Vector3(2, 0, 0), Quaternion.identity);
    }
}
