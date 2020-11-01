using Newtonsoft.Json;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class LargeStorageBox : StorageBox
    {
        public LargeStorageBox()
        {
            width = 2;
        }
    }
}
