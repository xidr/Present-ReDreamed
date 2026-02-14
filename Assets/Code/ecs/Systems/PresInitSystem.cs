using Scellecs.Morpeh.Systems;
using UnityEngine;
using Unity.IL2CPP.CompilerServices;
using Scellecs.Morpeh;
using TMPro;

#if ENABLE_IL2CPP
using Unity.IL2CPP.CompilerServices;
[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
#endif
[CreateAssetMenu(menuName = "ECS/Systems/" + nameof(PresInitSystem))]
public sealed class PresInitSystem : UpdateSystem
{
    private Filter filter;
    private AspectFactory<PresentationAspect> presentation;
    private Request<InitPresRequest> initRequest;

    public override void OnAwake()
    {
        this.filter = this.World.Filter.Extend<PresentationAspect>().Build();
        this.presentation = this.World.GetAspectFactory<PresentationAspect>();
        initRequest = World.GetRequest<InitPresRequest>();
    }

    public override void OnUpdate(float deltaTime)
    {
        foreach (var initRequestIter in initRequest.Consume())
        {
            foreach (var presEntity in filter)
            {
                if (presEntity.ID != initRequestIter.presEntityId)
                    continue;

                var pres = presentation.Get(presEntity);
                pres.GameObjectRef.gameObject.SetActive(true);
                Debug.Log("init");

                foreach (var child in pres.GameObjectRef.gameObject.GetComponentsInChildren<Transform>(true))
                {
                    if (child.parent != pres.GameObjectRef.gameObject.transform)
                        continue;

                    var slide = this.World.CreateEntity();

                    if (child.TryGetComponent<IsPresentationMarkerProvider>(out var filler))
                    {
                        slide.SetComponent(new HasChildren { ChildrenList = new System.Collections.Generic.List<Entity>()});
                        slide.SetComponent(new GameObjectRef { gameObject = child.gameObject });
                        slide.SetComponent(new IsPresentationMarker { });
                        slide.SetComponent(new IsControllableByPlayerMarker { auxMarker = 1 });
                        if (presEntity.Has<ShouldDisplaySlidesCount>())
                            slide.SetComponent(new ShouldDisplaySlidesCount { textFieldForCount = presEntity.GetComponent<ShouldDisplaySlidesCount>().textFieldForCount});
                    }
                    else
                    {
                        ref var slideHasChildrenComponent = ref slide.AddComponent<HasChildren>();
                        slideHasChildrenComponent.ChildrenList = new System.Collections.Generic.List<Entity>();
                        slide.SetComponent(new GameObjectRef { gameObject = child.gameObject});

                        foreach (var UIText in child.GetComponentsInChildren<TextMeshProUGUI>(true))
                        {
                            var text = this.World.CreateEntity();
                            text.SetComponent(new UITextRefW { UIText = UIText , originalText = UIText.text});
                            text.SetComponent(new HasParent { parentEntityId = slide.ID});
                            slideHasChildrenComponent.ChildrenList.Add(text);
                        }
                    }

                    if (pres.HasChildren.ChildrenList == null)
                        pres.HasChildren.ChildrenList = new System.Collections.Generic.List<Entity>();
                    pres.HasChildren.ChildrenList.Add(slide);


                    child.gameObject.SetActive(false);
                }
                pres.IsPresentationMarker.curSlideIndex = 0;
                World.GetRequest<ChangeSlideRequest>().Publish(new ChangeSlideRequest { changeDir = ChangeSlideRequest.Dir.FIRST, presEntityId = pres.Entity.ID });
                pres.Entity.AddComponent<IsActiveMarker>();

                World.GetEvent<PresInitEvent>().NextFrame(new PresInitEvent { presGO = pres.GameObjectRef.gameObject });
                

                }
            }
        }
    }