using UnityEngine;
using UnityEngine.UI;

public enum ToyType
{
    Human,
    Alien
}

public class Toy
{
    [SerializeField] public ToyType type;
    [SerializeField] public int _ID = -1;
    [SerializeField] private Image _image;
    [SerializeField] private string _name;

}
