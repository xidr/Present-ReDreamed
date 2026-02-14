using Scellecs.Morpeh;
using UnityEngine;
using Unity.IL2CPP.CompilerServices;
using TMPro;
using Scellecs.Morpeh.Providers;

[System.Serializable]
[Il2CppSetOption(Option.NullChecks, false)]
[Il2CppSetOption(Option.ArrayBoundsChecks, false)]
[Il2CppSetOption(Option.DivideByZeroChecks, false)]
public struct UITextRefW : IComponent {
    public TextMeshProUGUI UIText;
    public string originalText;
}



public sealed class UITextRefWProvider : MonoProvider<UITextRefW>
{
    private void Awake()
    {
        GetData().UIText = GetComponent<TextMeshProUGUI>();
        GetData().originalText = GetData().UIText.text;
    }
}