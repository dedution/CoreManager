using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Generation.RunnerWorld
{
    public class RunnerWorldNode : MonoBehaviour
    {
        public virtual void ClearNode()
        {
            // Clear props and obstacles
        }

        public virtual void RandomizeNode()
        {
            // Randomize props and obstacles and pickables
        }

        public float GetPosition()
        {
            return transform.localPosition.z;
        }

        public void SetPosition(float newPos)
        {
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, newPos);
        }

        public void SetPosition(Vector3 newPos)
        {
            transform.localPosition = newPos;
        }
    }
}