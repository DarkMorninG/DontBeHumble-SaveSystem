using UnityEngine;

namespace DBH.SaveSystem {
    public abstract class SaveAbleScriptableObject : ScriptableObject, ISavingListener {
        public virtual void AfterSaveGameLoad() {
        }
        public virtual void BeforeSaving() {}
    }
}