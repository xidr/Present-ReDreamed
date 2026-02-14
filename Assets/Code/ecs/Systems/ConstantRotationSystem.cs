using Scellecs.Morpeh.Helpers;
using Scellecs.Morpeh;
using UnityEngine;

#if ENABLE_IL2CPP
using Unity.IL2CPP.CompilerServices;
[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
#endif
[CreateAssetMenu(menuName = "ECS/Systems/" + nameof(ConstantRotationSystem))]
public sealed class ConstantRotationSystem : SimpleUpdateSystem<TransformRef, IsRotatingMarker> 
{
    protected override void Process(Entity entity, ref TransformRef transformRef, ref IsRotatingMarker isRotatatingMarker, in float deltaTime) 
    {
        transformRef.transform.Rotate(new Vector3(0, 0, Time.deltaTime * GameData.instance.presentationSettings.data.rotationSpeed));
    }
}