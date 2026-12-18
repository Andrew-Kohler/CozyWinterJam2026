using System;
using UnityEngine;
using UnityEngine.UI;

public enum ToyType
{
    Human,
    Alien
}

[Serializable]
public class Toy
{
    [SerializeField] private ToyType type;
    [SerializeField] public int _ID = -1;
    [SerializeField] private Image _image;
    [SerializeField] private string _name;

}
