using Scellecs.Morpeh.Systems;
using UnityEngine;
using Unity.IL2CPP.CompilerServices;
using System;
using Scellecs.Morpeh;

[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
[CreateAssetMenu(menuName = "ECS/Systems/" + nameof(SlideChangedEventHandlerSystem))]
public sealed class SlideChangedEventHandlerSystem : PresHandlingBase {
    private IDisposable slideChangedEventSub;

    public override void OnAwake() {
        base.OnAwake();
        this.filter = World.Filter.Extend<PresentationAspect>().With<IsDependablePres>().Build();

        slideChangedEventSub = World.GetEvent<SlideChangedEvent>().Subscribe(changes =>
        {
            foreach (var change in changes)
            {
                foreach (var presEntity in filter)
                {
                    var pres = presentation.Get(presEntity);

                    if (change.presGO != presEntity.GetComponent<IsDependablePres>().onWhatPresItDepends)
                        continue;

                    var isDependableComponent = presEntity.GetComponent<IsDependablePres>();
                    var index = 0;
                    foreach (var presGO in isDependableComponent.dependenciesList)
                    {
                        if (!presGO.onWhatItDependsList.Contains(change.newSlideGO))
                        {
                            index++;
                            continue;
                        }

                        if (index == pres.IsPresentationMarker.curSlideIndex)
                        {
                            break;
                        }
                        else
                        {
                            var isGreater = index > pres.IsPresentationMarker.curSlideIndex;
                            World.GetRequest<ChangeSlideRequest>().Publish(new ChangeSlideRequest
                            {
                                presEntityId = pres.Entity.ID,
                                changeDir = isGreater ? ChangeSlideRequest.Dir.NEXT : ChangeSlideRequest.Dir.PREV
                            }, true);
                        }
                    }
                }
            }
        });
    }

    public override void OnUpdate(float deltaTime) {
    }
}