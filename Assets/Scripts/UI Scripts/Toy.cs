using System;
using UnityEngine;
using UnityEngine.UI;

public enum ToyType
{
    Human,
    Alien
}

[Serializable]
public class Toy: MonoBehaviour
{
    [SerializeField] private ToyType type;
    [SerializeField] public int _ID = -1;
    [SerializeField] public Sprite _image;
    [SerializeField] private string _name;

}
