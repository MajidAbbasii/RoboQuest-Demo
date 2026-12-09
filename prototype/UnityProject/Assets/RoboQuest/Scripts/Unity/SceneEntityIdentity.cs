using UnityEngine;

namespace RoboQuest.Unity
{
    public sealed class SceneEntityIdentity : MonoBehaviour
    {
        [SerializeField] private string assetId = string.Empty;
        [SerializeField] private string instanceId = string.Empty;

        public string AssetId => assetId;
        public string InstanceId => instanceId;

        public void Initialise(string stableAssetId, string stableInstanceId)
        {
            assetId = stableAssetId;
            instanceId = stableInstanceId;
        }
    }
}
