using Scellecs.Morpeh.Systems;
using UnityEngine;
using Unity.IL2CPP.CompilerServices;
using Scellecs.Morpeh;

[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
[CreateAssetMenu(menuName = "ECS/Systems/" + nameof(HandleGameFlowSystem))]
public sealed class HandleGameFlowSystem : UpdateSystem {
    private Request<HandleGameflowRequest> m_handleRequest;
    private Filter filter;

    public override void OnAwake() {
        m_handleRequest = World.GetRequest<HandleGameflowRequest>();
        this.filter = this.World.Filter.With<ShouldHandleGameFlow>().Build();
    }

    public override void OnUpdate(float deltaTime) {
        foreach (var handleRequest in m_handleRequest.Consume()) 
        {
            foreach (var handler in filter)
            {
                string animatorTrigger = "";

                switch (handleRequest.requestEnum)
                {
                    case HandleGameflowRequest.HandleGameflowRequestEnum.INIT_DEINIT_GAME:
                        animatorTrigger = HandleGameflowRequest.HandleGameflowRequestEnum.INIT_DEINIT_GAME.ToString();
                        break;
                    case HandleGameflowRequest.HandleGameflowRequestEnum.INIT_DEINIT_SYSTEMS:
                        animatorTrigger = HandleGameflowRequest.HandleGameflowRequestEnum.INIT_DEINIT_SYSTEMS.ToString();
                        break;
                    case HandleGameflowRequest.HandleGameflowRequestEnum.INIT_DEINIT_PRES:
                        animatorTrigger = HandleGameflowRequest.HandleGameflowRequestEnum.INIT_DEINIT_PRES.ToString();
                        break;
                }

                handler.GetComponent<ShouldHandleGameFlow>().animator.SetTrigger(animatorTrigger);
            }
        }
    }
}