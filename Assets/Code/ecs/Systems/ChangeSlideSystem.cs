using Scellecs.Morpeh.Systems;
using UnityEngine;
using Unity.IL2CPP.CompilerServices;
using Scellecs.Morpeh;

[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
[CreateAssetMenu(menuName = "ECS/Systems/" + nameof(ChangeSlideSystem))]
public sealed class ChangeSlideSystem : PresHandlingBase {
    private Request<ChangeSlideRequest> changeSlideRequest;

    public override void OnAwake() {
        base.OnAwake();
        changeSlideRequest = World.GetRequest<ChangeSlideRequest>();
    }

    public override void OnUpdate(float deltaTime) {
        foreach (var changeSlideRequest in changeSlideRequest.Consume())
        {
            foreach (var presEntity in filter)
            {
                if (presEntity.ID != changeSlideRequest.presEntityId)
                    continue;
                var pres = presentation.Get(presEntity);
                var curSlide = pres.HasChildren.ChildrenList[pres.IsPresentationMarker.curSlideIndex];

                if (curSlide.Has<IsPresentationMarker>())
                {
                    curSlide.GetComponent<GameObjectRef>().gameObject.SetActive(false);
                    if (curSlide.Has<IsActiveMarker>())
                        World.GetRequest<DeinitPresRequest>().Publish(new DeinitPresRequest { presEntityId = curSlide.ID}, true);
                }
                else
                {
                    curSlide.GetComponent<GameObjectRef>().gameObject.SetActive(false);
                }

                var newSlideIndex = pres.IsPresentationMarker.curSlideIndex;

                switch (changeSlideRequest.changeDir)
                {
                    case ChangeSlideRequest.Dir.NEXT:
                        newSlideIndex = ++newSlideIndex % pres.HasChildren.ChildrenList.Count == 0 ? 0 : newSlideIndex;
                        break;
                    case ChangeSlideRequest.Dir.PREV:
                        newSlideIndex = --newSlideIndex < 0 ? pres.HasChildren.ChildrenList.Count - 1 : newSlideIndex;
                        break;
                    case ChangeSlideRequest.Dir.FIRST:
                        newSlideIndex = 0;
                        break;
                }

                pres.IsPresentationMarker.curSlideIndex = newSlideIndex;
                curSlide = pres.HasChildren.ChildrenList[pres.IsPresentationMarker.curSlideIndex];

                if (curSlide.Has<IsPresentationMarker>())
                {
                    curSlide.GetComponent<GameObjectRef>().gameObject.SetActive(true);
                    World.GetRequest<InitPresRequest>().Publish(new InitPresRequest { presEntityId = curSlide.ID }, true);
                }
                else
                {
                    curSlide.GetComponent<GameObjectRef>().gameObject.SetActive(true);
                    foreach (var curSlideTexts in curSlide.GetComponent<HasChildren>().ChildrenList)
                    {
                        ref var textComponent = ref curSlideTexts.GetComponent<UITextRefW>();

                        textComponent.UIText.text = "";
                    }
                    if (presEntity.Has<ShouldDisplaySlidesCount>())
                        presEntity.GetComponent<ShouldDisplaySlidesCount>().textFieldForCount.text = newSlideIndex+1 + "/" +pres.HasChildren.ChildrenList.Count; 
                }
                World.GetEvent<SlideChangedEvent>().NextFrame(new SlideChangedEvent
                {
                    newSlideGO = curSlide.GetComponent<GameObjectRef>().gameObject,
                    presGO = pres.GameObjectRef.gameObject
                });

                if (presEntity.Has<ShouldPlaySound>())
                {
                    World.GetRequest<PlaySoundRequest>().Publish(new PlaySoundRequest { transform = pres.GameObjectRef.gameObject.transform, soundType = presEntity.GetComponent<ShouldPlaySound>().soundType });
                    Debug.Log("RequestSent");

                }
            }
        }
    }
}