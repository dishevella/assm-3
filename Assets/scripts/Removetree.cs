using System.Collections.Generic;
using UnityEngine;

public class RemoveUnderwaterTrees : MonoBehaviour
{
    public Terrain terrain;
    public float offset = 0.5f; // 高度容差

    public void RemoveTreesUnderWater()
    {
        // 找到所有打了 "Water" 标签的水面
        GameObject[] waterObjects = GameObject.FindGameObjectsWithTag("Water");

        TerrainData data = terrain.terrainData;
        TreeInstance[] trees = data.treeInstances;
        List<TreeInstance> newTrees = new List<TreeInstance>();

        foreach (var tree in trees)
        {
            Vector3 worldPos = Vector3.Scale(tree.position, data.size) + terrain.transform.position;
            bool underwater = false;

            foreach (GameObject water in waterObjects)
            {
                float waterY = water.transform.position.y;
                Vector3 waterPos = water.transform.position;

                // 🟢 从每个湖上获取自己的 radius 值
                float radius = 50f;
                WaterArea area = water.GetComponent<WaterArea>();
                if (area != null)
                    radius = area.radius;

                // 检查是否在半径范围内且低于水面
                float distance = Vector2.Distance(
                    new Vector2(worldPos.x, worldPos.z),
                    new Vector2(waterPos.x, waterPos.z)
                );

                if (distance < radius && worldPos.y < waterY + offset)
                {
                    underwater = true;
                    break;
                }
            }

            if (!underwater)
                newTrees.Add(tree);
        }

        data.treeInstances = newTrees.ToArray();
        Debug.Log($"删除了 {trees.Length - newTrees.Count} 棵水下树。");
    }
}

