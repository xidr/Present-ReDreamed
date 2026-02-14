using Scellecs.Morpeh.Helpers;
using Scellecs.Morpeh;
using UnityEngine;
using System.Collections.Generic;

#if ENABLE_IL2CPP
using Unity.IL2CPP.CompilerServices;
[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
#endif
[CreateAssetMenu(menuName = "ECS/Systems/" + nameof(TextTypingSystem))]
public sealed class TextTypingSystem : SimpleUpdateSystem<UITextRefW> 
{
    private Dictionary<Entity, float> m_entityTimePairs = new Dictionary<Entity, float>();



    protected override void Process(Entity entity, ref UITextRefW uitextRefComponent, in float deltaTime) 
    {
        if (uitextRefComponent.UIText.text.Length != uitextRefComponent.originalText.Length)
        {
            m_entityTimePairs[entity] = m_entityTimePairs.ContainsKey(entity) ? m_entityTimePairs[entity] - Time.deltaTime : 0f;
            m_entityTimePairs[entity] -= Time.deltaTime;
            if (m_entityTimePairs[entity] <= 0)
            {
                uitextRefComponent.UIText.text = uitextRefComponent.originalText.Substring(0, uitextRefComponent.UIText.text.Length + 1);
                m_entityTimePairs[entity] = 1 / GameData.instance.presentationSettings.data.textTypingSpeed;
            }
        }
    }
}