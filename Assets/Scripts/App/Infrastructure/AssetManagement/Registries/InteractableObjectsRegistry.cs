using Toolbox.Settings;

namespace App.Infrastructure.AssetManagement.Registries
{
    [Settings("interactable_objects_registry", "Resources/Registries")]
    public class InteractableObjectsRegistry : ResourceLoadRegistry<InteractableObjectsId, InteractableObjectsRegistry>
    {
#if UNITY_EDITOR
        [UnityEditor.MenuItem("Settings/Registries/Interactable")]
        public static void Edit()
        {
            Instance = null;
            UnityEditor.Selection.activeObject = Instance;
            DirtyEditor();
        }
#endif
    }
}