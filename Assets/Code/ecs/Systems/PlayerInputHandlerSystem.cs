using Scellecs.Morpeh.Systems;
using UnityEngine;
using Unity.IL2CPP.CompilerServices;
using Scellecs.Morpeh;

[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
[CreateAssetMenu(menuName = "ECS/Systems/" + nameof(PlayerInputHandlerSystem))]
public sealed class PlayerInputHandlerSystem : UpdateSystem {
    public SuperInputActions playerInput;
    private Filter filter;
    private AspectFactory<PresentationAspect> presentation;
    private Request<ECSLogicRequest> m_ecsLogicRequest;
    private Filter filterActionBlocks;

    private bool nextStarted = false;
    private bool prevStarted = false;
    private bool ActDeactPres = false;
    private bool nextAuxStarted = false;
    private bool prevAuxStarted = false;
    private bool initdeinitgame = false;
    private bool initDeinitSystems = false;
    private Vector2 m_mousePosition2D;
    private bool zoom = false;

    public override void OnAwake() {
        this.filter = this.World.Filter.Extend<PresentationAspect>().Build();
        this.presentation = this.World.GetAspectFactory<PresentationAspect>();
        m_ecsLogicRequest = this.World.GetRequest<ECSLogicRequest>();
        filterActionBlocks = this.World.Filter.With<BlockAction>().Build();

        playerInput = new SuperInputActions();
        playerInput.Enable();

        playerInput.Presenting.Next.started += Next_started;
        playerInput.Presenting.Prev.started += Prev_started;
        playerInput.Presenting.ActivateDeactivatePresentation.performed += ActivateDeactivatePresentation_performed;
        playerInput.Presenting.NextAux.started += NextAux_started;
        playerInput.Presenting.PrevAux.started += PrevAux_started;
        playerInput.Presenting.Mouse.performed += Mouse_performed;
        playerInput.Presenting.InitDeinitGame.performed += InitDeinitGame_performed;
        playerInput.Presenting.InitDeinitSystems.performed += InitDeinitSystems_performed;
        playerInput.Presenting.Zoom.performed += Zoom_performed; ;


        nextStarted = false;
        prevStarted = false;
        ActDeactPres = false;
        nextAuxStarted = false;
        prevAuxStarted = false;
        initdeinitgame = false;
        initDeinitSystems = false;
        zoom = false;
}

private void Zoom_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        zoom = true;
    }

    private void InitDeinitSystems_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        initDeinitSystems = true;
    }

    private void InitDeinitGame_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        initdeinitgame = true;
    }


    private void Mouse_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        Vector2 mouseDelta = obj.ReadValue<Vector2>();
        // Use mouseDelta here
        //World.GetEvent<MousePositionChangedEvent>().NextFrame(new MousePositionChangedEvent { mousePosition2D = obj.ReadValue<Vector2>() });

    }

    private void PrevAux_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        prevAuxStarted = true;
    }

    private void NextAux_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        nextAuxStarted = true;
    }

    private void ActivateDeactivatePresentation_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        ActDeactPres = true;
    }

    private void Prev_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        prevStarted = true;
    }

    private void Next_started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        nextStarted = true;
    }

    public override void OnUpdate(float deltaTime) {
        m_mousePosition2D = playerInput.Presenting.Mouse.ReadValue<Vector2>();
        if (zoom || Mathf.Abs(m_mousePosition2D.x) < 20f && Mathf.Abs(m_mousePosition2D.y) < 20f)
        {
            var blockFlag = false;
            foreach (var block in filterActionBlocks)
            {
                if (block.GetComponent<BlockAction>().action == BlockAction.ActionsToBlock.LOOK_AROUND)
                    blockFlag = true;
            }
            if (!blockFlag)
            {
                if (zoom)
                     World.GetRequest<ChangeCameraZoomRequest>().Publish(new ChangeCameraZoomRequest { });
                else
                    World.GetEvent<MousePositionChangedEvent>().NextFrame(new MousePositionChangedEvent { mousePosition2D = m_mousePosition2D });
            }
        }

        zoom = false;

        if (initdeinitgame)
        {
            var blockFlag = false;

            foreach (var block in filterActionBlocks)
            {
                if (block.GetComponent<BlockAction>().action == BlockAction.ActionsToBlock.GAME_INIT_DEINIT)
                    blockFlag = true;
            }
            if (!blockFlag)
                World.GetRequest<HandleGameflowRequest>().Publish(new HandleGameflowRequest { requestEnum = HandleGameflowRequest.HandleGameflowRequestEnum.INIT_DEINIT_GAME });
        }
        initdeinitgame = false;

        if (initDeinitSystems)
        {
            var blockFlag = false;

            foreach (var block in filterActionBlocks)
            {
                if (block.GetComponent<BlockAction>().action == BlockAction.ActionsToBlock.SYSTEM_INIT_DEINIT)
                    blockFlag = true;
            }
            if (!blockFlag)
            {
                GameData.instance.presentationSettings.data.textTypingSpeed = 20;
                World.GetRequest<HandleGameflowRequest>().Publish(new HandleGameflowRequest { requestEnum = HandleGameflowRequest.HandleGameflowRequestEnum.INIT_DEINIT_SYSTEMS });
            }
        }
        initDeinitSystems = false;

        foreach (var entityPres in filter)
        {
            if (!entityPres.Has<IsControllableByPlayerMarker>())
                continue;

            if (entityPres.Has<IsActiveMarker>())
            {
                if (entityPres.GetComponent<IsControllableByPlayerMarker>().auxMarker == 0)
                {
                    if (nextStarted && prevStarted)
                        prevStarted = false;
                    if (nextStarted)
                    {
                        World.GetRequest<ChangeSlideRequest>().Publish(new ChangeSlideRequest { changeDir = ChangeSlideRequest.Dir.NEXT, presEntityId = entityPres.ID });
                    }

                    if (prevStarted)
                    {
                        World.GetRequest<ChangeSlideRequest>().Publish(new ChangeSlideRequest { changeDir = ChangeSlideRequest.Dir.PREV, presEntityId = entityPres.ID });
                    }
                }

                if (entityPres.GetComponent<IsControllableByPlayerMarker>().auxMarker == 1)
                {
                    if (nextAuxStarted && prevAuxStarted)
                        prevAuxStarted = false;
                    if (nextAuxStarted)
                    {
                        World.GetRequest<ChangeSlideRequest>().Publish(new ChangeSlideRequest { changeDir = ChangeSlideRequest.Dir.NEXT, presEntityId = entityPres.ID });
                    }

                    if (prevAuxStarted)
                    {
                        World.GetRequest<ChangeSlideRequest>().Publish(new ChangeSlideRequest { changeDir = ChangeSlideRequest.Dir.PREV, presEntityId = entityPres.ID });
                    }
                }
            }

            if (ActDeactPres && entityPres.GetComponent<IsControllableByPlayerMarker>().auxMarker == 0 && !entityPres.Has<IsDependablePres>())
            {
                var blockFlag = false;
                foreach (var block in filterActionBlocks)
                {
                    if (block.GetComponent<BlockAction>().action == BlockAction.ActionsToBlock.PRES_INIT_DEINIT)
                        blockFlag = true;
                }
                if (!blockFlag)
                {
                    Debug.Log("Test");
                    World.GetRequest <HandleGameflowRequest>().Publish(new HandleGameflowRequest { requestEnum = HandleGameflowRequest.HandleGameflowRequestEnum.INIT_DEINIT_PRES});

                }
            }
            if (entityPres.GetComponent<IsControllableByPlayerMarker>().auxMarker == 0 && !entityPres.Has<IsDependablePres>())
            foreach (var ecsRequest in m_ecsLogicRequest.Consume())
            {
                Debug.Log($"CATCH FIRE: {ecsRequest.type}");

                switch (ecsRequest.type)
                {
                    case ECSLogicRequest.ECSLogicRequestType.INIT_PRES:
                        Debug.Log("CATCH INIT");
                        World.GetRequest<InitPresRequest>().Publish(new InitPresRequest { presEntityId = entityPres.ID });
                        break;
                    case ECSLogicRequest.ECSLogicRequestType.DEINIT_PRES:
                        Debug.Log("CATCH DEINIT");
                        World.GetRequest<DeinitPresRequest>().Publish(new DeinitPresRequest { presEntityId = entityPres.ID });
                        break;
                    case ECSLogicRequest.ECSLogicRequestType.EMPTY_LORE:
                        GameData.instance.textMeshProUGUI.text = "";
                        break;
                }
            }


        }

        nextStarted = false;
        prevStarted = false;
        ActDeactPres = false;
        nextAuxStarted = false;
        prevAuxStarted = false;
    }


}