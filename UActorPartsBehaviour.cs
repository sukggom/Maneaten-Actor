using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace UG.Framework
{
    public abstract class UActorPartsBehaviour : UManagedBehaviour
    {
        internal UAssetID AssetID;
        public override void Initialize()
        {
            base.Initialize();
        }

        public override void UnInitialize()
        {
            base.UnInitialize();
        }

        public UAssetID GetAssetID()
        {
            return AssetID;
        }

        public virtual void AttachSkinnedMeshRenderer(Transform InRootBone)
        {

        }
    }
}
