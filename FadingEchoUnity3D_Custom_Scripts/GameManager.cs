using UnityEngine;
using System.IO;

public class GameManager : MonoBehaviour
{
    public Transform playerTransform;

    [System.Serializable]
    public class PlayerData
    {
        public float positionX;
        public float positionY;
        public float positionZ;
    }

    public void SavePlayerPosition()
    {
        PlayerData data = new PlayerData();
        data.positionX = playerTransform.position.x;
        data.positionY = playerTransform.position.y;
        data.positionZ = playerTransform.position.z;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + "/playerData.json", json);
    }

    public void LoadPlayerPosition()
    {
        if (File.Exists(Application.persistentDataPath + "/playerData.json"))
        {
            string json = File.ReadAllText(Application.persistentDataPath + "/playerData.json");
            PlayerData data = JsonUtility.FromJson<PlayerData>(json);

            Vector3 savedPosition = new Vector3(data.positionX, data.positionY, data.positionZ);
            Transform nearestTransform = FindNearestEmptyObject(savedPosition);
            if (nearestTransform != null)
            {
                playerTransform.position = nearestTransform.position;
            }
        }
    }

    private Transform FindNearestEmptyObject(Vector3 position)
    {
        GameObject[] emptyObjects = GameObject.FindGameObjectsWithTag("EmptyObject");
        Transform nearestTransform = null;
        float minDistance = float.MaxValue;

        foreach (GameObject obj in emptyObjects)
        {
            float distance = Vector3.Distance(position, obj.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestTransform = obj.transform;
            }
        }

        return nearestTransform;
    }

    private void OnApplicationQuit()
    {
        SavePlayerPosition();
    }
}
