using System;
using System.Collections.Generic;

[Serializable]
public class TableRandomBoxWrapper
{
    public List<TableRandomBox> RandomBoxes;
}
[Serializable]
public class TableRandomBox
{
    public int index;
    public RandomBoxTarget target;
    public RandomBoxEffectPlayer effectPlayer;
    public RandomBoxEffectColorBall effectBall;
    public string description;
    public string effectString;
    public int maximumCount;

}
