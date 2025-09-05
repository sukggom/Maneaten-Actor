using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace UG.Framework
{
    public abstract class UActorTransform
    {
        internal UBaseBehaviour Behaviour = null;

        internal void SetBehaviour(UBaseBehaviour InBehaviour)
        {
            Behaviour = InBehaviour;
        }

        public bool IsValidBehaviour()
        {
            return null == Behaviour ? false : true;
        }

        internal bool CheckValidBehaviour([CallerMemberName] string InMemberName = "")
        {
            if(!IsValidBehaviour())
            {
                ULogger.Error($"CheckValidFail. ");

                return false;
            }
            return true;
        }
 
        public void SetPosition(Vector3 position)
        {
            if (CheckValidBehaviour())
            {
                Behaviour.SetPosition(position);
            }
        }

        public void LookRotation(Vector3 direction)
        {
            if (CheckValidBehaviour())
            {
                Behaviour.LookRotation(direction);
            }
        }
        public virtual void SetLocalPosition(Vector3 position)
        {
            if (CheckValidBehaviour())
            {
                Behaviour.SetLocalPosition(position);
            }
        }

        public virtual void SetRotation(Quaternion qr)
        {
            if (CheckValidBehaviour())
            {
                Behaviour.SetRotation(qr);
            }
        }

        public virtual void SetLocalRotation(Quaternion localQr)
        {
            if (CheckValidBehaviour())
            {
                Behaviour.SetLocalRotation(localQr);
            }
        }

        public virtual void SetLocalEulerAngles(Vector3 Angles)
        {
            if (CheckValidBehaviour())
            {
                Behaviour.SetLocalEulerAngles(Angles);
            }
        }

        public virtual void SetLocalScale(Vector3 localScale)
        {
            if (CheckValidBehaviour())
            {
                Behaviour.SetLocalScale(localScale);
            }
        }
        public Vector3 GetPosition()
        {
            if (CheckValidBehaviour())
            {
                return Behaviour.GetPosition();
            }

            return default;
        }

        public Vector3 GetLocalPosition()
        {
            if (CheckValidBehaviour())
            { 
                return Behaviour.GetLocalPosition();
            }

            return default;
        }

        public Vector3 GetForward()
        {
            if (CheckValidBehaviour())
            {
                return Behaviour.GetForward();
            }

            return default;
        }

        public Vector3 GetRight()
        {
            if (CheckValidBehaviour())
            {
                return Behaviour.GetRight();
            }

            return default;
        }

        public Quaternion GetRotation()
        {
            if (CheckValidBehaviour())
            {
                return Behaviour.GetRotation();
            }
            return default;
        }

        public Quaternion GetYAxisRotation()
        {
            if (CheckValidBehaviour())
            {
                return Behaviour.GetYAxisRotation();
            }
            return default;
        }

        public Quaternion GetLocalRotation()
        {
            if (CheckValidBehaviour())
            {
                return Behaviour.GetLocalRotation();
            }
            return default;
        }

        public Vector3 GetScale()
        {
            if (CheckValidBehaviour())
            {
                return Behaviour.GetScale();
            }
            return default;
        }

        public virtual Vector3 GetAttachFXScale()
        {
            return Vector3.one;
        }
    }
}
