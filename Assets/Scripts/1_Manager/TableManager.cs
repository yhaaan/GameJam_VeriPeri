using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TableManager
{
    public List<TableRandomBox> tableRandomBox { get; private set; } = new();
    public List<TableSpawnBox> tableSpawnBox { get; private set; } = new();
    public void Init()
    {
        LoadData();
    }
    void LoadData()
    {
        TextAsset[] jsonFiles = Resources.LoadAll<TextAsset>("Tables");

        foreach(var file in jsonFiles)
        {
            if (file.name.Contains("RandomBox"))
            {
                // Assuming the JSON structure is correct and matches TableRandomBox
                TableRandomBoxWrapper data = JsonUtility.FromJson<TableRandomBoxWrapper>(file.text);
                foreach(var randomBox in data.RandomBoxes)
                {
                    if (randomBox != null)
                        tableRandomBox.Add(randomBox);
                    else
                        Debug.LogWarning("Found a null TableRandomBox entry in " + file.name);
                }
            }
            else if(file.name.Contains("SpawnBox"))
            {
                TableSpawnBoxWrapper data = JsonUtility.FromJson<TableSpawnBoxWrapper>(file.text);
                foreach(var spawnBox in data.SpawnBoxes)
                {
                    if (spawnBox != null)
                        tableSpawnBox.Add(spawnBox);
                    else
                        Debug.LogWarning("Found null TableSpawnBox in" + file.name);
                }
            }
        }
    }
    public TableRandomBox[] GetTableRandomBox(int num)
    {
        if(num > tableRandomBox.Count)
        {
            Debug.LogWarning("Requested more random boxes than available. Returning all available boxes.");
            num = tableRandomBox.Count;
        }
        return tableRandomBox.OrderBy(x=> UnityEngine.Random.value).Take(num).ToArray();
    }
}
