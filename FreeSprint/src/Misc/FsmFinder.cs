using UnityEngine;

namespace owd.FreeSprint
{
    public static class FsmFinder
    {
        public static PlayMakerFSM FindFsm(string fsmName)
        {
            foreach (var fsm in Object.FindObjectsOfType<PlayMakerFSM>(true)) // 'true' includes inactive
            {
                if (fsm.FsmName == fsmName)
                    return fsm;
            }
            return null;
        }
    }
}

