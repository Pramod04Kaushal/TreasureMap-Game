
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewLevelConfig",
    menuName = "ATAYA/Level Configuration"
)]
public class LevelConfig : ScriptableObject
{
    [Header("Level Information")]
    public int levelNumber = 1;
    public string levelName = "Level 01";

    [Header("Road Sections")]
    public List<RoadSectionSettings> roadSections =
        new List<RoadSectionSettings>();
}
