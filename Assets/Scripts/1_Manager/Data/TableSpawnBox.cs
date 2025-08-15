using System;
using System.Collections.Generic;

public class TableSpawnBoxWrapper
{
    public List<TableSpawnBox> SpawnBoxes;
}
[Serializable]
public class TableSpawnBox
{
    public int index;
    public int thresholdScore;
    public int numberOfBox;
}
