using Scellecs.Morpeh.Systems;
using UnityEngine;
using Unity.IL2CPP.CompilerServices;
using Scellecs.Morpeh;
using TMPro;
using UnityEngine.UI;

[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
[CreateAssetMenu(menuName = "ECS/Systems/" + nameof(PresDeinitSystem))]
public sealed class PresDeinitSystem : UpdateSystem
{
    private Filter filter;
    private AspectFactory<PresentationAspect> presentation;
    private Request<DeinitPresRequest> deinitRequest;

    public override void OnAwake()
    {
        this.filter = this.World.Filter.Extend<PresentationAspect>().Build();
        this.presentation = this.World.GetAspectFactory<PresentationAspect>();
        deinitRequest = World.GetRequest<DeinitPresRequest>();
    }

    public override void OnUpdate(float deltaTime)
    {
        foreach (var deinitRequestIter in deinitRequest.Consume())
        {
            foreach (var presEntity in filter)
            {
                if (presEntity.ID != deinitRequestIter.presEntityId)
                    continue;

                var pres = presentation.Get(presEntity);
                Debug.Log("Deinit");
                Debug.Log($"ENTITY ID: {presEntity.ID.ToString()}");
                Debug.Log($"CHILDREN ENTITY: {presEntity.GetComponent<HasChildren>().ChildrenList.Count}");
                Debug.Log($"CHILDREN: {pres.HasChildren.ChildrenList.Count}");
                foreach (var childEntity in pres.HasChildren.ChildrenList)
                {
                    Debug.Log("Deinit1.2");
                    //childEntity.GetComponent<GameObjectRef>().gameObject.SetActive(true);
                    if (childEntity.Has<IsPresentationMarker>())
                    {
                        World.GetRequest<DeinitPresRequest>().Publish(new DeinitPresRequest { presEntityId = childEntity.ID, shouldDeinitCompletely = true }, true);
                    }
                    else
                    {
                        foreach (var slideChildeEntity in childEntity.GetComponent<HasChildren>().ChildrenList)
                        {
                            ref var UITextRef = ref slideChildeEntity.GetComponent<UITextRefW>();
                            UITextRef.UIText.text = UITextRef.originalText;
                            World.RemoveEntity(slideChildeEntity);
                        }
                        World.RemoveEntity(childEntity);
                    }
                }
                Debug.Log("Deinit2");

                pres.HasChildren.ChildrenList.Clear();
                pres.GameObjectRef.gameObject.SetActive(false);
                pres.Entity.RemoveComponent<IsActiveMarker>();

                if (presEntity.Has<ShouldDisplaySlidesCount>())
                {
                    var shouldDisplaySlidesCountComponent = presEntity.GetComponent<ShouldDisplaySlidesCount>();
                    shouldDisplaySlidesCountComponent.textFieldForCount.text = "";
                }

                if (deinitRequestIter.shouldDeinitCompletely)
                {
                    pres.Entity.RemoveComponent<HasChildren>();
                    pres.Entity.RemoveComponent<GameObjectRef>();
                    World.RemoveEntity(presEntity);
                }
                else
                {
                    World.GetEvent<PresDeinitEvent>().NextFrame(new PresDeinitEvent { presGO = pres.GameObjectRef.gameObject });
                    Debug.Log("Deinit3");
                }

            }
        }
    }
}