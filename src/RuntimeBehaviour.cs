using System;
using UnityEngine;

namespace LeaveContainersOpen
{
    public sealed class RuntimeBehaviour : MonoBehaviour
    {
        public RuntimeBehaviour(IntPtr pointer) : base(pointer)
        {
        }

        private void Update()
        {
            ContainerMenuPatch.TickStuckRecovery();
            Plugin.ProcessPendingLanguageRefresh();
        }
    }
}
