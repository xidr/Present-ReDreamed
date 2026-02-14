using Scellecs.Morpeh;
using Scellecs.Morpeh.Providers;
using System.Collections.Generic;
using TMPro;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;
using static ECSLogicRequest;

[System.Serializable]
[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
public struct ShouldHandleGameFlow : IComponent {
    [HideInInspector]
    public Animator animator;
}

[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
public sealed class ShouldHandleGameFlowProvider : MonoProvider<ShouldHandleGameFlow> {
    [HideInInspector]
    private Dictionary<BlockAction.ActionsToBlock, BlockActionProvider> m_spawnedBlocksDicts;
    [SerializeField]
    private BlockActionProvider m_actionBlockPrefab;
    [SerializeField]
    private Transform m_forwardTransform;

    private void Awake()
    {
        GetData().animator = GetComponent<Animator>();
        m_spawnedBlocksDicts = new Dictionary<BlockAction.ActionsToBlock, BlockActionProvider>();
        SetActionBlock(BlockAction.ActionsToBlock.SYSTEM_INIT_DEINIT);
        SetActionBlock(BlockAction.ActionsToBlock.PRES_INIT_DEINIT);
        SetActionBlock(BlockAction.ActionsToBlock.LOOK_AROUND);
    }

    public void SetActionBlock(BlockAction.ActionsToBlock action)
    {
        m_spawnedBlocksDicts[action] = Instantiate(m_actionBlockPrefab);
        m_spawnedBlocksDicts[action].GetData().action = action;
    }

    public void UnsetActionBlock(BlockAction.ActionsToBlock action)
    {
        Debug.Log($"unset: {action}");
        if (!m_spawnedBlocksDicts.ContainsKey(action))
            return;
        var entityToRemove = m_spawnedBlocksDicts[action];
        m_spawnedBlocksDicts.Remove(action);
        Destroy(entityToRemove.gameObject);
    }

    public void PublishRequest(ECSLogicRequestType type)
    {
        Debug.Log("FIRE11");
        World.Default.GetRequest<ECSLogicRequest>().Publish(new ECSLogicRequest { type = type }, true);
        Debug.Log("FIRE");
    }

    public void PublishRequestPlayMusic()
    {

        World.Default.GetRequest<PlaySoundRequest>().Publish(new PlaySoundRequest { soundType = AudioManager.sounds.MUSIC }, true);
        Debug.Log("FIRE M");

    }

    public void PublishRequestPlaySound(AudioManager.sounds sound)
    {

        if ( sound == AudioManager.sounds.ADD_SOUND)
        {
            AudioManager.instance.PlaySound(m_forwardTransform, sound, false);
        }
        else
            AudioManager.instance.PlaySound(m_forwardTransform, sound);
        //World.Default.GetRequest<PlaySoundRequest>().Publish(new PlaySoundRequest { soundType = sound, transform = m_forwardTransform }, true);
        //Debug.Log("FIRE M");

    }

    public void PublishRequestPlaySoundOnRepeat(AudioManager.sounds sound)
    {

        AudioManager.instance.PlaySound(m_forwardTransform, sound, true, true);
        //World.Default.GetRequest<PlaySoundRequest>().Publish(new PlaySoundRequest { soundType = sound, transform = m_forwardTransform }, true);
        //Debug.Log("FIRE M");

    }

    public void StopSound(AudioManager.sounds sound)
    {
        AudioManager.instance.StopPlaying(sound);
    }

    public void Exit()
    {
        Application.Quit();
    }
}