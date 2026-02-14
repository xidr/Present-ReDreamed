using Scellecs.Morpeh.Systems;
using UnityEngine;
using Unity.IL2CPP.CompilerServices;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Collections;
using System;

[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
[CreateAssetMenu(menuName = "ECS/Systems/" + nameof(PresInitDeinitEventHandlerSystem))]
public sealed class PresInitDeinitEventHandlerSystem : PresHandlingBase {
    private IDisposable presInitEventSub;
    private IDisposable presDeinitEventSub;

    public override void OnAwake() {
        base.OnAwake();
        this.filter = World.Filter.Extend<PresentationAspect>().With<IsDependablePres>().Build();

        presInitEventSub = World.GetEvent<PresInitEvent>().Subscribe(changes =>
        {
            foreach (var change in changes)
            {
                foreach (var presEntity in filter)
                {

                    if (change.presGO != presEntity.GetComponent<IsDependablePres>().onWhatPresItDepends)
                        continue;

                    World.GetRequest<InitPresRequest>().Publish(new InitPresRequest { presEntityId = presEntity.ID }, true);
                }
            }
        });

        presDeinitEventSub = World.GetEvent<PresDeinitEvent>().Subscribe(changes =>
        {
            foreach (var change in changes)
            {
                foreach (var presEntity in filter)
                {

                    if (change.presGO != presEntity.GetComponent<IsDependablePres>().onWhatPresItDepends)
                        continue;

                    World.GetRequest<DeinitPresRequest>().Publish(new DeinitPresRequest { presEntityId = presEntity.ID }, true);
                }
            }
        });

    }

    public override void OnUpdate(float deltaTime) {
       
    }
}