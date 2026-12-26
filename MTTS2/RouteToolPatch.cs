using Game.Common;
using Game.Prefabs;
using Game.Tools;
using HarmonyLib;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;

namespace MTTS2
{
    [HarmonyPatch(typeof(RouteToolSystem), "OnUpdate")]
    public static class RouteToolPatch
    {
        private static readonly List<Entity> s_SwappedEntities = new List<Entity>();
        private static TransportType s_OriginalType = TransportType.None;
        private static bool s_IsSwapped = false;

        private static void Prefix(RouteToolSystem __instance)
        {
            s_IsSwapped = false;
            s_SwappedEntities.Clear();

            var prefab = __instance.prefab;
            if (prefab == null)
            {
                return;
            }

            var world = __instance.World;
            var entityManager = world.EntityManager;
            var prefabSystem = world.GetExistingSystemManaged<PrefabSystem>();
            if (prefabSystem == null)
            {
                return;
            }

            if (!prefabSystem.TryGetEntity(prefab, out Entity routeEntity) ||
                !entityManager.HasComponent<TransportLineData>(routeEntity))
            {
                return;
            }

            var lineData = entityManager.GetComponentData<TransportLineData>(routeEntity);
            TransportType targetType = lineData.m_TransportType;

            if (targetType == TransportType.Train)
            {
                s_OriginalType = TransportType.Subway;
            }
            else if (targetType == TransportType.Subway)
            {
                s_OriginalType = TransportType.Train;
            }
            else
            {
                return;
            }

            var query = entityManager.CreateEntityQuery(
                ComponentType.ReadWrite<TransportStopData>(),
                ComponentType.Exclude<Deleted>()
            );

            using (var entities = query.ToEntityArray(Allocator.Temp))
            {
                for (int i = 0; i < entities.Length; i++)
                {
                    Entity entity = entities[i];
                    var stopData = entityManager.GetComponentData<TransportStopData>(entity);
                    if (stopData.m_TransportType == s_OriginalType)
                    {
                        stopData.m_TransportType = targetType;
                        entityManager.SetComponentData(entity, stopData);
                        s_SwappedEntities.Add(entity);
                    }
                }
            }

            if (s_SwappedEntities.Count > 0)
            {
                s_IsSwapped = true;
            }
        }

        private static void Postfix(RouteToolSystem __instance)
        {
            if (!s_IsSwapped)
            {
                return;
            }

            var entityManager = __instance.World.EntityManager;

            // Burst Job 側と競合せんように完了を待ってから元に戻す
            entityManager.CompleteAllTrackedJobs();

            for (int i = 0; i < s_SwappedEntities.Count; i++)
            {
                Entity entity = s_SwappedEntities[i];
                if (entityManager.Exists(entity) && entityManager.HasComponent<TransportStopData>(entity))
                {
                    var stopData = entityManager.GetComponentData<TransportStopData>(entity);
                    stopData.m_TransportType = s_OriginalType;
                    entityManager.SetComponentData(entity, stopData);
                }
            }

            s_SwappedEntities.Clear();
            s_IsSwapped = false;
        }
    }
}