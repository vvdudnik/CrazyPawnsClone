namespace App.Infrastructure
{
    public class SceneData
    {
        public readonly string SceneName;
        public readonly string ParentScene;

        public SceneData(string sceneName, string parentScene)
        {
            SceneName = sceneName;
            ParentScene = parentScene;
        }
    }
}