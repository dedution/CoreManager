using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using core.gameplay;
using System.Linq;

namespace core.modules
{
    public class ActorModule : BaseModule
    {
        private GameActor m_playerController;

        public GameActor PlayerController
        {
            set { m_playerController = value; }
            get { return m_playerController; }
        }

        private Dictionary<Type, List<GameActor>> m_registeredActors = new Dictionary<Type, List<GameActor>>();
        private delegate void ActorUpdater();
        private ActorUpdater UpdateActors;

        // TODO
        // Pooling and handling of game objects such as particles
        // Needs to be created a Pool class to be reused across other modules and game logic

        public override void onInitialize()
        {
            
        }

        public void RegisterActor(GameActor actor)
        {
            if (!ReferenceEquals(actor, null))
            {
                if (!m_registeredActors.ContainsKey(actor.GetType().BaseType))
                    m_registeredActors.Add(actor.GetType().BaseType, new List<GameActor>());

                m_registeredActors[actor.GetType().BaseType].Add(actor);

                if (actor.actorUpdatesViaManager)
                    UpdateActors += actor.onUpdate;
            }
        }

        public void UnregisterActor(GameActor actor)
        {
            if (!ReferenceEquals(actor, null))
            {
                if (m_registeredActors.ContainsKey(actor.GetType().BaseType))
                    m_registeredActors[actor.GetType().BaseType].Remove(actor);

                if (actor.actorUpdatesViaManager)
                    UpdateActors -= actor.onUpdate;
            }
        }

        // Returns actors based on class type and gameobject instance id
        public T[] FindActors<T>(int actorInstanceID)
        {
            if(m_registeredActors.ContainsKey(typeof(T)) || typeof(T).IsSubclassOf(typeof(T)))
                return m_registeredActors[typeof(T)].Where(actor => actor.gameObject.GetInstanceID() == actorInstanceID).Cast<T>().ToArray();
            else
                return null;
        }

        public T[] FindActorsInCollisionRange<T>(float searchRadius, Vector3 searchPoint,  LayerMask searchLayer)
        {
            Collider[] hitColliders = Physics.OverlapSphere(searchPoint, searchRadius, searchLayer);
            List<T> availableActors = new List<T>();

            for (int i = 0; i < hitColliders.Length; i++)
            {
                T[] actors = FindActors<T>(hitColliders[i].gameObject.GetInstanceID());

                if (!ReferenceEquals(actors, null))
                    availableActors.AddRange(actors);
            }

            return availableActors.ToArray();
        }

        public override void UpdateModule(float deltaTime, float unscaledDeltaTime)
        {
            if (!ReferenceEquals(UpdateActors, null))
                UpdateActors();
        }
    }
}