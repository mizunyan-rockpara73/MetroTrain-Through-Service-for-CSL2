using Colossal.Serialization.Entities;
using Game;
using Game.Common;
using Game.Net;
using Game.Prefabs;
using Unity.Collections;
using Unity.Entities;

namespace MTTS2
{
    public partial class TrackCompatibilitySystem : GameSystemBase
    {
        private EntityQuery m_TrackQuery;
        private EntityQuery m_TrackLaneQuery;
        private EntityQuery m_RouteConnQuery;
        private PrefabSystem m_PrefabSystem;

        protected override void OnCreate()
        {
            base.OnCreate();
            Mod.log.Info("[MTTS2] TrackCompatibilitySystem OnCreate");

            m_PrefabSystem = World.GetOrCreateSystemManaged<PrefabSystem>();

            m_TrackQuery = GetEntityQuery(new EntityQueryDesc
            {
                All = new[] { ComponentType.ReadWrite<TrackData>() },
                None = new[] { ComponentType.ReadOnly<Deleted>() }
            });

            m_TrackLaneQuery = GetEntityQuery(new EntityQueryDesc
            {
                All = new[] { ComponentType.ReadWrite<TrackLaneData>() },
                None = new[] { ComponentType.ReadOnly<Deleted>() }
            });

            m_RouteConnQuery = GetEntityQuery(new EntityQueryDesc
            {
                All = new[] { ComponentType.ReadWrite<RouteConnectionData>() },
                None = new[] { ComponentType.ReadOnly<Deleted>() }
            });
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);
            Mod.log.Info($"[MTTS2] OnGameLoadingComplete: mode={mode}");

            if (mode == GameMode.Game)
            {
                ApplyTrackCompatibility();
                ApplyRouteCompatibility();
            }
        }

        protected override void OnUpdate()
        {
        }

        private void ApplyTrackCompatibility()
        {
            var entities = m_TrackQuery.ToEntityArray(Allocator.Temp);
            int trackUpdated = 0;

            Layer trackLayers = Layer.TrainTrack | Layer.SubwayTrack;

            foreach (var entity in entities)
            {
                var trackData = EntityManager.GetComponentData<TrackData>(entity);
                bool isTrain = (trackData.m_TrackType & TrackTypes.Train) != 0;
                bool isSubway = (trackData.m_TrackType & TrackTypes.Subway) != 0;

                if (isTrain || isSubway)
                {
                    trackData.m_TrackType |= (TrackTypes.Train | TrackTypes.Subway);
                    EntityManager.SetComponentData(entity, trackData);
                    trackUpdated++;

                    if (EntityManager.HasComponent<NetData>(entity))
                    {
                        var netData = EntityManager.GetComponentData<NetData>(entity);

                        if ((netData.m_RequiredLayers & trackLayers) != 0)
                        {
                            netData.m_RequiredLayers |= trackLayers;
                        }
                        if ((netData.m_ConnectLayers & trackLayers) != 0)
                        {
                            netData.m_ConnectLayers |= (trackLayers | Layer.Pathway);
                        }

                        EntityManager.SetComponentData(entity, netData);
                    }

                    if (EntityManager.HasComponent<NetGeometryData>(entity))
                    {
                        var geoData = EntityManager.GetComponentData<NetGeometryData>(entity);
                        bool changed = false;

                        if ((geoData.m_MergeLayers & trackLayers) != 0)
                        {
                            geoData.m_MergeLayers |= trackLayers;
                            changed = true;
                        }

                        if ((geoData.m_IntersectLayers & trackLayers) != 0)
                        {
                            geoData.m_IntersectLayers |= trackLayers;
                            changed = true;
                        }

                        if (changed)
                        {
                            EntityManager.SetComponentData(entity, geoData);
                        }
                    }
                }
            }
            entities.Dispose();
            Mod.log.Info($"[MTTS2] TrackData updated: {trackUpdated} entities.");

            var laneEntities = m_TrackLaneQuery.ToEntityArray(Allocator.Temp);
            int laneUpdated = 0;

            foreach (var entity in laneEntities)
            {
                var laneData = EntityManager.GetComponentData<TrackLaneData>(entity);
                bool isTrain = (laneData.m_TrackTypes & TrackTypes.Train) != 0;
                bool isSubway = (laneData.m_TrackTypes & TrackTypes.Subway) != 0;

                if (isTrain || isSubway)
                {
                    laneData.m_TrackTypes |= (TrackTypes.Train | TrackTypes.Subway);
                    EntityManager.SetComponentData(entity, laneData);
                    laneUpdated++;
                }
            }
            laneEntities.Dispose();
            Mod.log.Info($"[MTTS2] TrackLaneData updated: {laneUpdated} entities.");
        }

        private void ApplyRouteCompatibility()
        {
            var connEntities = m_RouteConnQuery.ToEntityArray(Allocator.Temp);
            int connUpdated = 0;
            TrackTypes targetTracks = TrackTypes.Train | TrackTypes.Subway;

            foreach (var entity in connEntities)
            {
                var connData = EntityManager.GetComponentData<RouteConnectionData>(entity);

                if (connData.m_AccessConnectionType == RouteConnectionType.Pedestrian &&
                    (connData.m_RouteTrackType & targetTracks) != 0)
                {
                    var before = connData.m_RouteTrackType;
                    connData.m_RouteTrackType |= targetTracks;
                    EntityManager.SetComponentData(entity, connData);
                    connUpdated++;

                    string name = m_PrefabSystem.GetPrefabName(entity);
                    Mod.log.Info($"[MTTS2] ROUTE_CONN updated: {name} | {before} -> {connData.m_RouteTrackType}");
                }
            }
            connEntities.Dispose();
            Mod.log.Info($"[MTTS2] RouteConnectionData updated: {connUpdated} entities.");
        }
    }
}