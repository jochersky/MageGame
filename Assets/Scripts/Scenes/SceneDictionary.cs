using System.Collections.Generic;

public enum StageScenes {
    DUNGEON1,
    DUNGEON2,
    JUNGLE1,
    JUNGLE2,
    ICECAVE1,
    ICECAVE2,
    END
}

public class SceneDictionary
{
    private readonly Dictionary<StageScenes, string> _configs = new Dictionary<StageScenes, string>();
    
    public SceneDictionary()
    {
        _configs[StageScenes.DUNGEON1] = "Level 1";
        _configs[StageScenes.DUNGEON2] = "TransitionArea1";
        _configs[StageScenes.JUNGLE1] = "Level 2";
        _configs[StageScenes.JUNGLE2] = "TransitionArea2";
        _configs[StageScenes.ICECAVE1] = "Level 3";
        _configs[StageScenes.ICECAVE2] = "TransitionArea3";
    }

    public string GetSceneName(StageScenes stage)
    {
        return _configs[stage];
    }
}
